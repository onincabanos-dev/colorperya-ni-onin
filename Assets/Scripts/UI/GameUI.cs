using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace ColorPerya
{
    public class GameUI : MonoBehaviour
    {
        static readonly string[] Names = { "PULA", "ASUL", "DILAW", "BERDE", "PUTI", "ROSAS" };
        static readonly Color[] Tints = { Color.red, new Color(.2f,.4f,1), Color.yellow, new Color(.1f,.7f,.2f), Color.white, new Color(1,.45f,.75f) };
        Game game;
        System.Numerics.BigInteger shown;
        int pick = -1, rolled = -1;
        int[] dice = { 0, 1, 2 };
        bool rolling;
        string message = "Pick a color";

        [RuntimeInitializeOnLoadMethod]
        static void Boot() { new GameObject("GameUI").AddComponent<GameUI>(); }

        void Start()
        {
            Application.targetFrameRate = 60;
            try
            {
                var store = new SaveStore(Path.Combine(Application.persistentDataPath, "score.txt"));
                var rng = new System.Random();
                game = new Game(store, rng.Next);
                shown = game.Score;
                if (store.Recovered) message = "Save was damaged. Restored what was possible.";
            }
            catch (Exception e) { Debug.LogException(e); message = "Cannot load your score. Restart the app."; }
        }

        IEnumerator Play()
        {
            Round r;
            try { r = game.Play(pick); }
            catch (Exception e) { Debug.LogException(e); message = "Could not save. Free some storage."; yield break; }
            rolling = true; rolled = -1; message = "Rolling...";
            for (int n = 0; n < 12; n++)
            {
                for (int i = 0; i < 3; i++) dice[i] = UnityEngine.Random.Range(0, Game.Colors);
                yield return new WaitForSeconds(.08f);
            }
            dice = r.Dice; shown = game.Score; rolling = false;
            message = "Your color: " + Names[pick] + "\n" + (r.Matches == 0 ? "No match. Try again!" : r.Matches + " match! +" + Game.Format(r.Gained));
            rolled = pick;
        }

        bool Block(Rect r, Color c, string text, int size)
        {
            GUI.color = c; GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = c.grayscale > .55f ? Color.black : Color.white;
            var s = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = size, wordWrap = true, fontStyle = FontStyle.Bold };
            var content = new GUIContent(text);
            s.wordWrap = false;
            while (s.fontSize > 12) { var z = s.CalcSize(content); if (z.x <= r.width && z.y <= r.height) break; s.fontSize -= 2; }
            GUI.Label(r, content, s);
            GUI.color = Color.white;
            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }

        void OnGUI()
        {
            var safe = Screen.safeArea;
            float k = Mathf.Min(safe.width / 1080f, safe.height / 1800f);
            var origin = new Vector3(safe.x + (safe.width - 1080 * k) / 2, Screen.height - safe.yMax + (safe.height - 1800 * k) / 2);
            GUI.matrix = Matrix4x4.TRS(origin, Quaternion.identity, new Vector3(k, k, 1));

            var score = Game.Format(shown);
            // Very long scores wrap every 25 digit groups so they stay inside the panel.
            var groups = score.Split(',');
            var lines = new System.Text.StringBuilder("POINTS\n");
            for (int i = 0; i < groups.Length; i++)
                lines.Append(groups[i]).Append(i == groups.Length - 1 ? "" : (i % 25 == 24 ? ",\n" : ","));
            Block(new Rect(40, 40, 1000, 300), new Color(.12f,.12f,.2f), lines.ToString(), 80);
            for (int i = 0; i < 3; i++)
            {
                var d = new Rect(40 + i * 340, 380, 320, 320);
                if (dice[i] == rolled) Block(new Rect(d.x - 14, d.y - 14, d.width + 28, d.height + 28), Color.white, "", 12);
                if (dice[i] == rolled) Block(new Rect(d.x - 7, d.y - 7, d.width + 14, d.height + 14), Color.black, "", 12);
                Block(d, Tints[dice[i]], Names[dice[i]], 60);
            }
            Block(new Rect(40, 730, 1000, 150), Color.black, message, 48);
            for (int i = 0; i < Game.Colors; i++)
            {
                var r = new Rect(40 + (i % 3) * 340, 920 + (i / 3) * 270, 320, 250);
                if (pick == i) Block(new Rect(r.x - 10, r.y - 10, r.width + 20, r.height + 20), Color.white, "", 12);
                if (Block(r, Tints[i], Names[i] + (pick == i ? "\nSELECTED" : ""), 56) && !rolling) pick = i;
            }
            bool ready = game != null && pick >= 0 && !rolling;
            if (Block(new Rect(40, 1500, 1000, 220), ready ? new Color(.9f,.45f,0) : Color.gray, "ROLL", 90) && ready)
                StartCoroutine(Play());
        }
    }
}
