using System;
using System.Collections.Generic;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;

namespace BodyCues
{
    // Support for the Downed mod, including nearby players
    public partial class BodyCuesSystem
    {
        bool wasDowned;
        bool helperNear;
        readonly HashSet<string> spotted = new HashSet<string>();

        // Set by the Downed mod (SiiMeR). Always false without it.
        static bool IsDowned(ITreeAttribute attr) => attr.GetBool("downed");

        // The gap is measured from one line to the next, including time on screen
        void TickDowned(IClientPlayer self)
        {
            var attr = self.Entity.WatchedAttributes;

            // A slightly wider range to leave stops flickering at the edge
            double range = config.NearbyRadius + (helperNear ? 5 : 0);
            bool near = config.ShowNearbyMessages && Nearby(self, range)
                .Exists(p => !IsDowned(p.Entity.WatchedAttributes));
            if (near && !helperNear && config.ShowWhenDowned) { visible = 0; wait = 1; }
            helperNear = near;

            if (visible > 0 && --visible == 0) hud.Hide();
            if (!config.ShowWhenDowned || --wait > 0) return;

            int min = Math.Max(1, config.DownedMinSecondsBetween);
            wait = rand.Next(min, Math.Max(min, config.DownedMaxSecondsBetween) + 1);

            var lines = EventCues(attr, helperNear ? "hope" : "downed");
            if (lines.Count > 0) Say(lines);
        }

        // Reacts once to each downed player, until they get up or are left well behind
        bool SpotDowned(IClientPlayer self)
        {
            var mode = self.WorldData.CurrentGameMode;
            if (!config.ShowNearbyMessages || !self.Entity.Alive || mode == EnumGameMode.Spectator) return false;

            var keep = new HashSet<string>();
            bool isNew = false;
            foreach (var other in Nearby(self, config.NearbyRadius + 5))
            {
                if (!IsDowned(other.Entity.WatchedAttributes)) continue;
                if (spotted.Contains(other.PlayerUID)) keep.Add(other.PlayerUID);
                else if (other.Entity.Pos.XYZ.DistanceTo(self.Entity.Pos.XYZ) <= config.NearbyRadius)
                {
                    keep.Add(other.PlayerUID);
                    isNew = true;
                }
            }
            spotted.Clear();
            spotted.UnionWith(keep);

            if (isNew) Say(EventCues(self.Entity.WatchedAttributes, "found"));
            return isNew;
        }

        // Other living, non-spectating players within range
        List<IPlayer> Nearby(IClientPlayer self, double range)
        {
            var found = new List<IPlayer>();
            foreach (var other in capi.World.AllOnlinePlayers)
            {
                if (other?.Entity == null || other.PlayerUID == self.PlayerUID || !other.Entity.Alive) continue;
                if (other.WorldData?.CurrentGameMode == EnumGameMode.Spectator) continue;
                if (other.Entity.Pos.XYZ.DistanceTo(self.Entity.Pos.XYZ) <= range) found.Add(other);
            }
            return found;
        }
    }
}
