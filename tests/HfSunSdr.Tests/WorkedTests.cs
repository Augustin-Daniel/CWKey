using System;
using HfSunSdr.Logging;
using HfSunSdr.Settings;
using HfSunSdr.Spots;
using Xunit;

public class WorkedTests
{
    [Fact]
    public void ParsesAdifAndGivesStatus()
    {
        var q1 = new Qso { Call = "ik0abc", FrequencyHz = 14_025_000, Name = "Città" };
        var q2 = new Qso { Call = "DL1AA", FrequencyHz = 7_012_000 };
        string adi = Adif.Header + Adif.Record(q1) + "\n" + Adif.Record(q2) + "\n<CALL:5>K1ABC <FREQ:9>21.025000 <EOR>\n";
        string path = System.IO.Path.GetTempFileName();
        System.IO.File.WriteAllText(path, adi);
        var w = new WorkedLog();
        Assert.Equal(3, w.Load(path));
        Assert.Equal(WorkedStatus.Dupe, w.Status("IK0ABC", "20m"));
        Assert.Equal(WorkedStatus.OtherBand, w.Status("ik0abc", "40m"));
        Assert.Equal(WorkedStatus.Dupe, w.Status("K1ABC", "15m"));
        Assert.Equal(WorkedStatus.New, w.Status("OH2BH", "20m"));
        w.Add("OH2BH", "20m");
        Assert.Equal(WorkedStatus.Dupe, w.Status("OH2BH", "20m"));
        Assert.Equal(WorkedStatus.New, new WorkedLog().Status("X", "20m"));
        Assert.Equal(0, new WorkedLog().Load(path + ".missing"));
        System.IO.File.Delete(path);
    }

    [Fact]
    public void SerialFormat()
    {
        var s = new AppSettings { Nr = 7 };
        Assert.Equal("007", s.SerialText());
        s.ContestMode = true;
        Assert.Equal("TT7", s.SerialText());
        s.Nr = 1090; Assert.Equal("1TNT", s.SerialText());
        s.CutNumbers = false; Assert.Equal("1090", s.SerialText());
    }

    [Fact]
    public void SupportWindowTiming()
    {
        var now = DateTime.UtcNow;
        var s = new AppSettings { FirstUseUtc = now };
        for (int i = 1; i <= 5; i++) { s.ContestUses = i; Assert.False(s.SupportDue(now)); }
        s.ContestUses = 6; Assert.True(s.SupportDue(now));
        s.ContestUses = 1; Assert.True(s.SupportDue(now.AddDays(31)));
    }

    [Fact]
    public void PileupPatterns()
    {
        var t = DateTime.UtcNow;
        var p = new Pileup599();
        p.Add(14_025_000, t); p.Add(14_026_000, t);
        Assert.Equal(1000, p.Spacing);
        Assert.Equal(PileupPattern.None, p.Analyze().pattern);
        p.Add(14_027_100, t);
        var a = p.Analyze();
        Assert.Equal(PileupPattern.StepUp, a.pattern);
        Assert.InRange(a.nextHz, 14_028_000, 14_028_300);

        p.Clear();
        p.Add(14_030_000, t); p.Add(14_028_000, t); p.Add(14_026_000, t);
        Assert.Equal(PileupPattern.StepDown, p.Analyze().pattern);

        p.Clear();
        p.Add(14_025_000, t); p.Add(14_027_000, t); p.Add(14_025_100, t); p.Add(14_027_050, t);
        var z = p.Analyze();
        Assert.Equal(PileupPattern.ZigZag, z.pattern);
        Assert.Equal(14_025_100, z.nextHz);

        p.Clear();
        p.Add(14_025_000, t); p.Add(14_025_120, t); p.Add(14_025_000, t);
        Assert.Equal(PileupPattern.Fixed, p.Analyze().pattern);
        // dopo 10 minuti la storia ricomincia
        p.Add(14_030_000, t.AddMinutes(11));
        Assert.Single(p.History);
    }
}
