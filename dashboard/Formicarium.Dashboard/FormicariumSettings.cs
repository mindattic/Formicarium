using Formicarium.Dashboard.Services;
using MindAttic.Vault.Databases;
using MindAttic.Vault.Settings;
using MindAttic.Vault.Settings.Manifest;

namespace Formicarium.Dashboard;

/// <summary>
/// The dashboard's settings in <c>%APPDATA%\MindAttic\Formicarium\settings.json</c>, edited in
/// MindAttic.Vault.Desktop. Imported once from the old <c>appsettings.json</c> keys; read at startup.
/// </summary>
[SettingsApp(AppId, "Formicarium", Icon = "bug", Description = "Ant colony dashboard: climate control, telemetry and camera.")]
public sealed class FormicariumSettings
{
    public const string AppId = "Formicarium";

    [Setting("Controller", Order = 1)]
    public ControllerSettings Controller { get; set; } = new();

    [Setting("Camera", Order = 2)]
    public CameraSettings Camera { get; set; } = new();

    [Setting("Database", Group = "Storage", Order = 3,
        Help = "Optional SQL Server connection string for telemetry and build progress. Empty uses the MindAttic Vault Databases entry 'Formicarium' on mindattic-01.",
        NotSecret = true)]
    public string DatabaseConnection { get; set; } = "";

    /// <summary>The MindAttic Vault Databases entry the dashboard's database comes from (login <c>app_formicarium</c>).</summary>
    public const string DatabaseEntry = "Formicarium";

    /// <summary>
    /// The connection string the dashboard opens: the Database setting when it names a remote server, otherwise
    /// the Vault Databases entry <see cref="DatabaseEntry"/> (<c>%APPDATA%\MindAttic\Databases\providers.json</c>,
    /// server mindattic-01). There is no LocalDB or localhost fallback: a missing entry throws, naming it.
    /// </summary>
    public string ResolveDatabaseConnection(Func<string, string?>? vault = null)
    {
        if (!string.IsNullOrWhiteSpace(DatabaseConnection) && !IsLocalConnection(DatabaseConnection))
            return DatabaseConnection;
        vault ??= entry => DatabaseRegistry.Default.Resolve(entry, AppId);
        var resolved = vault(DatabaseEntry);
        if (string.IsNullOrWhiteSpace(resolved))
            throw new InvalidOperationException(
                $"No Formicarium database: add the MindAttic Vault Databases entry '{DatabaseEntry}' (%APPDATA%\\MindAttic\\Databases\\providers.json, server mindattic-01, login app_formicarium).");
        return resolved;
    }

    /// <summary>
    /// True for a connection string on this machine (LocalDB, localhost, <c>.</c>, <c>(local)</c>): the pre-mindattic-01
    /// databases, which the dashboard no longer uses (FOR-T113).
    /// </summary>
    public static bool IsLocalConnection(string? connection)
    {
        if (string.IsNullOrWhiteSpace(connection)) return false;
        string server;
        try
        {
            var b = new System.Data.Common.DbConnectionStringBuilder { ConnectionString = connection };
            server = (b.TryGetValue("Server", out var v) || b.TryGetValue("Data Source", out v) || b.TryGetValue("Address", out v)
                || b.TryGetValue("Addr", out v) || b.TryGetValue("Network Address", out v)) ? v?.ToString() ?? "" : "";
        }
        catch (ArgumentException) { return false; }
        server = server.Trim();
        if (server.StartsWith("tcp:", StringComparison.OrdinalIgnoreCase)) server = server[4..];
        if (server.StartsWith("np:", StringComparison.OrdinalIgnoreCase) || server.StartsWith("lpc:", StringComparison.OrdinalIgnoreCase))
            server = server[(server.IndexOf(':') + 1)..];
        var host = server.Split('\\', ',')[0].Trim();
        return host.Length == 0
            || host == "."
            || host.StartsWith("(localdb)", StringComparison.OrdinalIgnoreCase)
            || host.Equals("(local)", StringComparison.OrdinalIgnoreCase)
            || host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
            || host == "127.0.0.1" || host == "::1"
            || host.Equals(Environment.MachineName, StringComparison.OrdinalIgnoreCase);
    }

    public sealed class ControllerSettings
    {
        [Setting("Use the simulator", Group = "Controller", Order = 1,
            Help = "On: a simulated colony, no hardware needed. Off: talk to the ESP32 at the address below.")]
        public bool UseSimulator { get; set; } = true;

        [Setting("ESP32 address", Group = "Controller", Order = 2,
            Help = "Base URL of the controller on your network, used when the simulator is off.")]
        [UrlSetting]
        public string BaseAddress { get; set; } = "http://formicarium.local";
    }

    public sealed class CameraSettings
    {
        [Setting("Stream URL", Group = "Camera", Order = 1,
            Help = "MJPEG or snapshot URL of the IR-capable IP camera. Empty hides the camera page content.")]
        public string StreamUrl { get; set; } = "";
    }

    /// <summary>
    /// Loads the Vault settings. On the first run after LAMP, values in the old <c>appsettings.json</c>
    /// keys (Controller:*, Camera:StreamUrl, ConnectionStrings:Formicarium) are imported so nothing changes. A saved
    /// or imported LocalDB or localhost connection is dropped, so the database comes from the Vault Databases entry.
    /// </summary>
    public static FormicariumSettings Load(IConfiguration? legacy = null, ISettingsStore<FormicariumSettings>? store = null)
    {
        store ??= JsonSettingsStore<FormicariumSettings>.ForSettingsApp();
        if (!store.Exists() && legacy is not null)
        {
            var imported = new FormicariumSettings();
            imported.Controller.UseSimulator = legacy.GetValue("Controller:UseSimulator", imported.Controller.UseSimulator);
            imported.Controller.BaseAddress = legacy["Controller:BaseAddress"] is { Length: > 0 } b ? b : imported.Controller.BaseAddress;
            imported.Camera.StreamUrl = legacy["Camera:StreamUrl"] ?? imported.Camera.StreamUrl;
            imported.DatabaseConnection = legacy.GetConnectionString("Formicarium") is { Length: > 0 } c ? c : imported.DatabaseConnection;
            store.Save(imported);
        }
        var settings = store.LoadOrSeed();
        if (IsLocalConnection(settings.DatabaseConnection))
        {
            settings.DatabaseConnection = "";
            store.Save(settings);
        }
        return settings;
    }

    /// <summary>Registers the controller client the settings choose: the simulator, or HTTP to the ESP32.</summary>
    public void AddControllerClient(IServiceCollection services)
    {
        if (Controller.UseSimulator)
        {
            services.AddSingleton<IFormicariumClient, FakeFormicariumClient>();
            return;
        }
        if (string.IsNullOrWhiteSpace(Controller.BaseAddress))
            throw new InvalidOperationException("Set the ESP32 address in MindAttic Vault (Formicarium tab) or turn the simulator on.");
        services.AddHttpClient<IFormicariumClient, HttpFormicariumClient>(http =>
        {
            http.BaseAddress = new Uri(Controller.BaseAddress);
            // Short, because the control loop matters more than this request does. A wedged HTTP
            // call must not pile up behind the poller.
            http.Timeout = TimeSpan.FromSeconds(4);
        });
    }
}
