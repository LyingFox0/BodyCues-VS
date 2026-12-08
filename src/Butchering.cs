using System;
using System.Collections.Generic;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;

namespace BodyCues
{
    // Support for the Butchering mod
    public partial class BodyCuesSystem
    {
        Dictionary<string, int> carcasses;
        long workStart = -1;
        long nextWorkLine;

        void CheckButchering(float dt)
        {
            var player = capi.World?.Player;
            if (player?.Entity == null || !player.Entity.Alive || IsDowned(player.Entity.WatchedAttributes))
            {
                carcasses = null;
                workStart = -1;
                return;
            }

            // Carcasses are items, so watch for new ones arriving in your own slots
            var now = new Dictionary<string, int>();
            foreach (var name in new[] { "hotbar", "backpack", "mouse" })
            {
                var inventory = player.InventoryManager.GetOwnInventory(name);
                if (inventory == null) continue;
                foreach (var slot in inventory)
                {
                    var code = slot?.Itemstack?.Collectible?.Code;
                    if (code == null || code.Domain != "butchering" || !code.Path.StartsWith("dead")) continue;
                    now.TryGetValue(code.Path, out int count);
                    now[code.Path] = count + slot.Itemstack.StackSize;
                }
            }
            string found = null;
            if (carcasses != null)
            {
                foreach (var pair in now)
                {
                    carcasses.TryGetValue(pair.Key, out int before);
                    if (pair.Value <= before) continue;
                    found = pair.Key.EndsWith("-rotten") ? "rotten" : pair.Key.EndsWith("-bledout") ? "bledout" : "carry";
                }
            }
            carcasses = now;
            if (found != null) SayButchering(found);

            // Holding right click on a Butchering block
            string work = null;
            var selection = player.CurrentBlockSelection;
            if (capi.Input.InWorldMouseButton.Right && selection?.Position != null)
            {
                var block = AimedBlock(selection.Position);
                if (block != null && block.Domain == "butchering")
                {
                    string held = player.InventoryManager.ActiveHotbarSlot?.Itemstack?.Collectible?.Code?.Path ?? "";
                    bool knife = held.Contains("knife");
                    if (block.Path.StartsWith("butcherhook") && knife) work = "skinning";
                    else if (block.Path.StartsWith("butchertable") && (knife || held.Contains("cleaver"))) work = "butchering";
                    else if (block.Path.StartsWith("smokingrack") && held.Length > 0) work = "smoking";
                }
            }
            long time = capi.World.ElapsedMilliseconds;
            if (work == null) { workStart = -1; return; }
            if (workStart < 0) workStart = time;
            // Smoking is a single click; knife work must be held for a moment
            if ((work == "smoking" || time - workStart >= 1000) && time >= nextWorkLine)
            {
                SayButchering(work);
                nextWorkLine = time + Math.Max(1, config.ButcheringSecondsBetween) * 1000L;
            }
        }

        // The code of the block aimed at. The wide butcher table is partly made of
        // the game's "multiblock" filler blocks, so look beside those for the table.
        AssetLocation AimedBlock(BlockPos pos)
        {
            var code = capi.World.BlockAccessor.GetBlock(pos)?.Code;
            if (code == null || !code.Path.StartsWith("multiblock")) return code;

            for (int dx = -2; dx <= 2; dx++)
            {
                for (int dz = -2; dz <= 2; dz++)
                {
                    var near = capi.World.BlockAccessor.GetBlock(pos.AddCopy(dx, 0, dz))?.Code;
                    if (near != null && near.Domain == "butchering" && near.Path.StartsWith("butchertable")) return near;
                }
            }
            return code;
        }

        void SayButchering(string moment)
        {
            if (!config.ShowButchering) return;
            var lines = EventCues(capi.World.Player.Entity.WatchedAttributes, moment);
            if (lines.Count > 0) Say(lines);
        }
    }
}
