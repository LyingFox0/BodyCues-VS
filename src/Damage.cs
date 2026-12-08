using System;
using System.Collections.Generic;
using Vintagestory.API.Client;
using Vintagestory.API.Common;

namespace BodyCues
{
    public partial class BodyCuesSystem
    {
        float lastHealth = -1;

        void CheckDamage(float dt)
        {
            var player = capi.World?.Player;
            var tree = player?.Entity?.WatchedAttributes.GetTreeAttribute("health");
            if (tree == null || !player.Entity.Alive || IsDowned(player.Entity.WatchedAttributes)) { lastHealth = -1; return; }

            float health = tree.GetFloat("currenthealth");
            // The small margin ignores rounding noise
            bool hurt = lastHealth >= 0 && health < lastHealth - 0.05f;
            lastHealth = health;
            if (!hurt || !config.ShowOnDamage) return;
            // Don't let food poisoning immediately cover the eating message
            if (capi.World.ElapsedMilliseconds - foodMessageAt < 3000) return;

            var mode = player.WorldData.CurrentGameMode;
            if (mode == EnumGameMode.Creative || mode == EnumGameMode.Spectator) return;

            var lines = GetCues(player.Entity.WatchedAttributes, "damage");
            // Guarantees a line, even with an older config that has no damage groups
            if (lines.Count == 0) lines.Add(("Ow!", ""));
            Say(lines);
        }
    }
}
