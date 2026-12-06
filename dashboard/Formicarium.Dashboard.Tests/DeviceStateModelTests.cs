using System.Text.RegularExpressions;
using Formicarium.Dashboard.Models;
using NUnit.Framework;

namespace Formicarium.Dashboard.Tests;

/// <summary>
/// Helpers in Models/DeviceState.cs, plus parity with the firmware's fault bits: a silent drift
/// between the two would mislabel safety alarms.
/// </summary>
[TestFixture]
public sealed class DeviceStateModelTests
{
    private static readonly Faults[] PriorityOrder =
    [
        Faults.NoValidReadingSinceBoot,
        Faults.NestOverTemp,
        Faults.WaterSupplyEmpty,
        Faults.RefillCutoff,
        Faults.SubstrateDry,
        Faults.SubstrateOverWet,
        Faults.NestBottomTempUnusable,
        Faults.NestTopTempUnusable,
        Faults.OutworldTempUnusable,
        Faults.NestHumidityUnusable,
        Faults.OutworldHumidityUnusable,
        Faults.SoilMoistureUnusable
    ];

    private static readonly HashSet<Faults> NonCritical =
    [
        Faults.SubstrateOverWet,
        Faults.NestTopTempUnusable,
        Faults.OutworldTempUnusable,
        Faults.NestHumidityUnusable,
        Faults.OutworldHumidityUnusable,
        Faults.SoilMoistureUnusable
    ];

    [Test]
    public void Describe_ZeroMask_ReturnsNothing()
    {
        Assert.That(FaultText.Describe(0), Is.Empty);
    }

    [Test]
    public void Describe_AllBits_ReturnsOneEntryPerBitInPriorityOrder()
    {
        var all = PriorityOrder.Aggregate(0, (mask, flag) => mask | (int)flag);

        var described = FaultText.Describe(all).ToList();

        Assert.That(described, Has.Count.EqualTo(PriorityOrder.Length));
        Assert.That(described.Select(d => d.Text).Distinct().Count(), Is.EqualTo(PriorityOrder.Length));

        // Each flag alone must produce the text at the same index in the all-bits list.
        for (var i = 0; i < PriorityOrder.Length; i++)
        {
            var single = FaultText.Describe((int)PriorityOrder[i]).ToList();
            Assert.That(single, Has.Count.EqualTo(1), PriorityOrder[i].ToString());
            Assert.That(described[i], Is.EqualTo(single[0]), PriorityOrder[i].ToString());
        }
    }

    [Test]
    public void Describe_CoversEveryDeclaredFaultBit()
    {
        var declared = Enum.GetValues<Faults>().Where(f => f != Faults.None).ToHashSet();

        Assert.That(PriorityOrder.ToHashSet(), Is.EquivalentTo(declared));
    }

    [TestCaseSource(nameof(AllFlags))]
    public void Describe_SingleBit_YieldsOneEntryWithExpectedCriticalFlag(Faults flag)
    {
        var described = FaultText.Describe((int)flag).ToList();

        Assert.That(described, Has.Count.EqualTo(1));
        Assert.That(described[0].Text, Is.Not.Empty);
        Assert.That(described[0].Critical, Is.EqualTo(!NonCritical.Contains(flag)));
    }

    [Test]
    public void Describe_MultipleBits_AreReturnedInPriorityOrderNotBitOrder()
    {
        var mask = (int)(Faults.NestBottomTempUnusable | Faults.NestOverTemp | Faults.SubstrateDry);

        var texts = FaultText.Describe(mask).Select(d => d.Text).ToList();
        var expected = new[] { Faults.NestOverTemp, Faults.SubstrateDry, Faults.NestBottomTempUnusable }
            .Select(f => FaultText.Describe((int)f).Single().Text)
            .ToList();

        Assert.That(texts, Is.EqualTo(expected));
    }

    [Test]
    public void Describe_UnknownHighBits_AreIgnored()
    {
        var unknown = 1 << 20;

        Assert.That(FaultText.Describe(unknown), Is.Empty);
        Assert.That(
            FaultText.Describe(unknown | (int)Faults.NestOverTemp).ToList(),
            Is.EqualTo(FaultText.Describe((int)Faults.NestOverTemp).ToList()));
    }

    [Test]
    public void FaultsEnum_MatchesFirmwareFaultsByNameAndValue()
    {
        var firmware = ReadFirmwareFaults();
        var dashboard = Enum.GetValues<Faults>().ToDictionary(f => f.ToString(), f => (int)f);

        Assert.That(firmware, Is.Not.Empty);
        Assert.That(dashboard, Is.EquivalentTo(firmware));
    }

    [TestCase(0, "Red", "#d4614a")]
    [TestCase(1, "Green", "#7fb069")]
    [TestCase(2, "Blue", "#5b8dd9")]
    public void Channels_KnownChannels_HaveNameAndColour(int channel, string name, string css)
    {
        Assert.That(Channels.Name(channel), Is.EqualTo(name));
        Assert.That(Channels.Css(channel), Is.EqualTo(css));
    }

    [TestCase(-1)]
    [TestCase(3)]
    [TestCase(99)]
    public void Channels_UnknownChannel_FallsBack(int channel)
    {
        Assert.That(Channels.Name(channel), Is.EqualTo("?"));
        Assert.That(Channels.Css(channel), Is.EqualTo("#6b625a"));
    }

    [Test]
    public void Timestamp_ConvertsUnixMilliseconds()
    {
        var state = new DeviceState { TimestampUnixMs = 1_700_000_000_123 };

        Assert.That(state.Timestamp, Is.EqualTo(new DateTimeOffset(2023, 11, 14, 22, 13, 20, 123, TimeSpan.Zero)));
        Assert.That(state.Timestamp.Offset, Is.EqualTo(TimeSpan.Zero));
    }

    [Test]
    public void Timestamp_Zero_IsUnixEpoch()
    {
        Assert.That(new DeviceState().Timestamp, Is.EqualTo(DateTimeOffset.UnixEpoch));
    }

    private static IEnumerable<Faults> AllFlags => PriorityOrder;

    /// <summary>
    /// Parses the firmware's <c>enum Faults</c> straight from source (the firmware targets
    /// nanoFramework, so its assembly cannot be referenced from here).
    /// </summary>
    private static Dictionary<string, int> ReadFirmwareFaults()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        string? path = null;
        while (dir is not null)
        {
            var candidate = Path.Combine(
                dir.FullName, "firmware", "Formicarium.Controller", "Core", "Control", "SafetyWatchdog.cs");
            if (File.Exists(candidate))
            {
                path = candidate;
                break;
            }

            dir = dir.Parent;
        }

        Assert.That(path, Is.Not.Null, "firmware SafetyWatchdog.cs not found above the test output folder");

        var source = File.ReadAllText(path!);
        var body = Regex.Match(source, @"enum\s+Faults\s*\{(?<body>.*?)\}", RegexOptions.Singleline);
        Assert.That(body.Success, Is.True, "enum Faults not found in firmware source");

        var members = new Dictionary<string, int>();
        foreach (Match m in Regex.Matches(body.Groups["body"].Value, @"^\s*(?<name>\w+)\s*=\s*(?<value>\d+)\s*,?\s*$", RegexOptions.Multiline))
        {
            members[m.Groups["name"].Value] = int.Parse(m.Groups["value"].Value);
        }

        return members;
    }
}
