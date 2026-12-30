using System;
using System.IO;
using System.Numerics;
using System.Text;

namespace ColorPerya
{
    public class Round { public int[] Dice; public int Matches; public BigInteger Gained; }

    public class Game
    {
        public const int Colors = 6, PointsPerMatch = 100;
        readonly Func<int, int> next;
        readonly SaveStore store;
        public BigInteger Score { get; private set; }
        public Game(SaveStore store, Func<int, int> next)
        {
            this.store = store; this.next = next; Score = store.Load();
        }
        // Points are only ever added. The score is saved before the UI animates.
        public Round Play(int pick)
        {
            if (pick < 0 || pick >= Colors) throw new ArgumentOutOfRangeException(nameof(pick));
            var r = new Round { Dice = new int[3] };
            for (int i = 0; i < 3; i++)
            {
                r.Dice[i] = next(Colors);
                if (r.Dice[i] == pick) r.Matches++;
            }
            var total = BigInteger.Min(Score + r.Matches * PointsPerMatch, SaveStore.MaxScore);
            r.Gained = total - Score;
            store.Save(total);
            Score = total;
            return r;
        }
        public static string Format(BigInteger v)
        {
            var s = new StringBuilder(BigInteger.Abs(v).ToString());
            for (int i = s.Length - 3; i > 0; i -= 3) s.Insert(i, ',');
            return (v.Sign < 0 ? "-" : "") + s;
        }
    }

    public class SaveStore
    {
        public const int MaxDigits = 1000;
        public static readonly BigInteger MaxScore = BigInteger.Pow(10, MaxDigits) - 1;
        readonly string path;
        public bool Recovered { get; private set; }
        public SaveStore(string path) { this.path = path; }

        // Scores only go up, so the highest valid copy is the latest one.
        // Read errors are thrown, so an unreadable save is never treated as zero.
        public BigInteger Load()
        {
            bool mainOk = TryRead(path, out var best);
            foreach (var f in new[] { path + ".tmp", path + ".bak" })
                if (TryRead(f, out var v) && v > best) best = v;
            Recovered = !mainOk && (File.Exists(path) || File.Exists(path + ".tmp") || File.Exists(path + ".bak"));
            if (!mainOk && File.Exists(path)) File.Copy(path, path + ".corrupt", true);
            return best;
        }

        public void Save(BigInteger score)
        {
            if (score < 0 || score > MaxScore) throw new ArgumentOutOfRangeException(nameof(score));
            var tmp = path + ".tmp";
            // Back up the last good copy before touching tmp.
            if (TryRead(path, out _)) File.Copy(path, path + ".bak", true);
            else if (TryRead(tmp, out _)) File.Copy(tmp, path + ".bak", true);
            var bytes = Encoding.ASCII.GetBytes(score + ";");
            using (var s = new FileStream(tmp, FileMode.Create, FileAccess.Write))
            {
                s.Write(bytes, 0, bytes.Length);
                s.Flush(true);
            }
            File.Delete(path);
            File.Move(tmp, path);
        }

        // Format: digits followed by ";" so a truncated file is detected.
        static bool TryRead(string file, out BigInteger v)
        {
            v = 0;
            if (!File.Exists(file) || new FileInfo(file).Length > MaxDigits + 1) return false;
            var t = File.ReadAllText(file);
            if (t.Length < 2 || t[t.Length - 1] != ';') return false;
            for (int i = 0; i < t.Length - 1; i++) if (t[i] < '0' || t[i] > '9') return false;
            v = BigInteger.Parse(t.Substring(0, t.Length - 1));
            return true;
        }
    }
}
