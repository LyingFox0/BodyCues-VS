using System;
using System.Collections.Generic;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;

namespace BodyCues
{
    // The random timer and reading the player's current needs
    public partial class BodyCuesSystem
    {
        int wait = 10;
        long? consumedAt;
        long? drankAt;

        // Needs that only show when something happens, never on the random timer
        static readonly HashSet<string> EventNeeds = new HashSet<string>
        {
            "damage", "downed", "found", "hope",
            "carry", "skinning", "bledout", "butchering", "rotten", "smoking"
        };

        void Tick(float dt)
        {
            var player = capi.World?.Player;
            if (player?.Entity == null) return;

            bool downed = IsDowned(player.Entity.WatchedAttributes) && player.Entity.Alive;
            if (downed != wasDowned)
            {
                wasDowned = downed;
                helperNear = false;
                visible = 0;
                hud.Hide();
                wait = downed ? 2 : Math.Max(1, config.MinSecondsBetween);
            }
            if (downed)
            {
                TickDowned(player);
                return;
            }

            if (SpotDowned(player)) return;

            if (visible > 0)
            {
                if (--visible == 0) hud.Hide();
                return;
            }

            if (--wait > 0) return;
            int min = Math.Max(1, config.MinSecondsBetween);
            wait = rand.Next(min, Math.Max(min, config.MaxSecondsBetween) + 1);

            var mode = player.WorldData.CurrentGameMode;
            if (!player.Entity.Alive || mode == EnumGameMode.Creative || mode == EnumGameMode.Spectator) return;

            var lines = GetCues(player.Entity.WatchedAttributes);
            if (lines.Count == 0) return;

            Say(lines);
        }

        List<(string Text, string Color)> GetCues(ITreeAttribute attr, string state = null, List<CueGroup> groups = null)
        {
            var list = new List<(string Text, string Color)>();
            foreach (var group in groups ?? config.Cues)
            {
                if (group?.Need == null || group.Messages == null) continue;
                string need = group.Need.Trim().ToLowerInvariant();
                // Event groups are used only for their event, ranged by your health
                bool isEvent = EventNeeds.Contains(need);
                if (state == null ? isEvent : need != state) continue;
                if (state == null && IsQuiet(need)) continue;
                if (!ClassMatches(group.Class, attr.GetString("characterClass", ""))) continue;
                double? value = Read(attr, isEvent ? "health" : need);
                if (value == null || value < group.From || value >= group.To) continue;
                foreach (var message in group.Messages)
                {
                    if (!string.IsNullOrWhiteSpace(message)) list.Add((message, group.Color));
                }
            }
            return list;
        }

        // Falls back to the built-in lines for configs made by older versions
        List<(string Text, string Color)> EventCues(ITreeAttribute attr, string state)
        {
            var lines = GetCues(attr, state);
            return lines.Count > 0 ? lines : GetCues(attr, state, CueConfig.Defaults());
        }

        // "" = everyone, "hunter" = only hunters, "!hunter" = everyone else
        static bool ClassMatches(string wanted, string actual)
        {
            if (string.IsNullOrWhiteSpace(wanted)) return true;
            wanted = wanted.Trim();
            bool not = wanted.StartsWith("!");
            return string.Equals(wanted.TrimStart('!'), actual, StringComparison.OrdinalIgnoreCase) != not;
        }

        // Current value of a need, or null if it isn't available
        static double? Read(ITreeAttribute attr, string need)
        {
            switch (need)
            {
                case "always": return 0;
                case "hunger": return 100 * Fraction(attr.GetTreeAttribute("hunger"), "currentsaturation", "maxsaturation");
                case "health": return 100 * Fraction(attr.GetTreeAttribute("health"), "currenthealth", "maxhealth");
                case "thirst":
                    var thirst = ThirstTree(attr);
                    if (thirst == null) return null;
                    float max = thirst.GetFloat("maxThirst", 1500);
                    return max > 0 ? 100 * thirst.GetFloat("currentThirst") / max : (double?)null;
                case "bodytemp": return attr.GetTreeAttribute("bodyTemp")?.GetFloat("bodytemp", 37);
                case "wetness": return 100 * attr.GetFloat("wetness");
                case "stability": return 100 * attr.GetDouble("temporalStability", 1);
                default: return null;
            }
        }

        static float Fraction(ITreeAttribute tree, string current, string max)
        {
            if (tree == null) return 1;
            float m = tree.GetFloat(max);
            return m > 0 ? tree.GetFloat(current) / m : 1;
        }

        // Set by Hydrate or Diedrate. Null without it.
        static ITreeAttribute ThirstTree(ITreeAttribute attr)
        {
            var tree = attr.GetTreeAttribute("thirst");
            return tree != null && tree.HasAttribute("currentThirst") ? tree : null;
        }

        // True for a while after eating or drinking, so reminders don't nag
        bool IsQuiet(string need)
        {
            if (need == "hunger") return Within(consumedAt, config.HungerQuietSeconds);
            if (need == "thirst") return Within(drankAt, config.ThirstQuietSeconds);
            return false;
        }

        bool Within(long? since, int seconds) =>
            since != null && capi.World.ElapsedMilliseconds - since.Value < seconds * 1000L;
    }
}
