using System;
using System.Collections.Generic;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using System.Globalization;

namespace BodyCues
{
    // Choosing a line to show
    public partial class BodyCuesSystem
    {
        int visible = 0;
        string last = "";
        readonly Queue<string> recent = new Queue<string>();

        void Say(List<(string Text, string Color)> lines)
        {
            if (lines.Count == 0) return;
            if (lines.Exists(l => l.Text != last)) lines.RemoveAll(l => l.Text == last);
            var cue = lines[rand.Next(lines.Count)];
            last = cue.Text;
            hud.Show(cue.Text, ParseColor(cue.Color) ?? ParseColor(config.TextColor) ?? new double[] { 1, 1, 1, 1 });
            // Long messages stay up a little longer so they can be read
            visible = Math.Max(Math.Max(1, config.SecondsOnScreen), (int)Math.Ceiling(cue.Text.Length / 14.0));
        }

        // Picks a random entry, avoiding recently used lines where possible
        T Fresh<T>(List<T> options, System.Func<T, string> textOf)
        {
            var unused = options.FindAll(o => !recent.Contains(textOf(o)));
            var pool = unused.Count > 0 ? unused : options;
            var pick = pool[rand.Next(pool.Count)];
            recent.Enqueue(textOf(pick));
            while (recent.Count > 12) recent.Dequeue();
            return pick;
        }

        // Reads "#RRGGBB". Returns null if empty or invalid.
        static double[] ParseColor(string hex)
        {
            hex = hex?.Trim().TrimStart('#');
            if (hex == null || hex.Length != 6) return null;
            if (!int.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int rgb)) return null;
            return new double[] { ((rgb >> 16) & 255) / 255.0, ((rgb >> 8) & 255) / 255.0, (rgb & 255) / 255.0, 1 };
        }
    }
}
