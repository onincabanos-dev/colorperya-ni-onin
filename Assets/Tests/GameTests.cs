using System.IO;
using System.Numerics;
using NUnit.Framework;
using ColorPerya;

public class GameTests
{
    string dir, file;
    [SetUp] public void Up() { dir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()); Directory.CreateDirectory(dir); file = Path.Combine(dir, "s"); }
    [TearDown] public void Down() { Directory.Delete(dir, true); }

    [Test] public void Formats() => Assert.AreEqual("1,000,000", Game.Format(1000000));
    [Test] public void BeyondLong()
    {
        var big = BigInteger.Parse("99999999999999999999");
        new SaveStore(file).Save(big);
        var g = new Game(new SaveStore(file), n => 0);
        g.Play(0);
        Assert.AreEqual(big + 300, new SaveStore(file).Load());
    }
    [Test] public void MissNeverDeducts()
    {
        var g = new Game(new SaveStore(file), n => 1);
        Assert.AreEqual(0, (int)g.Play(0).Gained);
        Assert.AreEqual(0, (int)g.Score);
    }
    [Test] public void CorruptFallsBackToBackup()
    {
        var s = new SaveStore(file); s.Save(100); s.Save(200);
        File.WriteAllText(file, "20");
        Assert.AreEqual((BigInteger)100, s.Load());
        Assert.IsTrue(s.Recovered);
    }

    [Test] public void MaxDigitsRoundTrips()
    {
        new SaveStore(file).Save(SaveStore.MaxScore);
        Assert.AreEqual(SaveStore.MaxScore, new SaveStore(file).Load());
    }
    [Test] public void RejectsOutOfRangeAndKeepsSave()
    {
        var s = new SaveStore(file); s.Save(500);
        Assert.Throws<System.ArgumentOutOfRangeException>(() => s.Save(SaveStore.MaxScore + 1));
        Assert.Throws<System.ArgumentOutOfRangeException>(() => s.Save(-1));
        Assert.AreEqual((BigInteger)500, s.Load());
    }
    [Test] public void ScoreStopsAtMax()
    {
        new SaveStore(file).Save(SaveStore.MaxScore - 50);
        var g = new Game(new SaveStore(file), n => 0);
        Assert.AreEqual((BigInteger)50, g.Play(0).Gained);
        Assert.AreEqual(SaveStore.MaxScore, g.Score);
    }
    [Test] public void NewerTmpBeatsOlderBackup()
    {
        File.WriteAllText(file, "9"); // damaged
        File.WriteAllText(file + ".tmp", "300;");
        File.WriteAllText(file + ".bak", "200;");
        var s = new SaveStore(file);
        Assert.AreEqual((BigInteger)300, s.Load());
        s.Save(400);
        Assert.AreEqual((BigInteger)400, s.Load());
        Assert.AreEqual("300;", File.ReadAllText(file + ".bak"));
    }
    [TestCase(0, 0)] [TestCase(1, 100)] [TestCase(2, 200)] [TestCase(3, 300)]
    public void EachMatchAdds100(int matches, int expected)
    {
        int i = 0;
        var g = new Game(new SaveStore(file), n => i++ < matches ? 2 : 3);
        var r = g.Play(2);
        Assert.AreEqual(matches, r.Matches);
        Assert.AreEqual((BigInteger)expected, g.Score);
    }
}
