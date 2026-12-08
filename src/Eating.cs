using System;
using System.Collections.Generic;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.GameContent;

namespace BodyCues
{
    // Eating and drinking messages
    public partial class BodyCuesSystem
    {
        float lastSaturation = -1;
        float lastWater = -1;
        string eatCode = "";
        bool eatLiquid;
        long releasedAt;
        float thirstBefore;
        float pendingGain;
        long pendingAt;
        long foodMessageAt = -10000;
        float sipTotal;
        long lastSip;
        long nextDrinkLine;
        string drinkCode = "";

        void CheckEating(float dt)
        {
            var player = capi.World?.Player;
            var tree = player?.Entity?.WatchedAttributes.GetTreeAttribute("hunger");
            if (tree == null || !player.Entity.Alive) { lastSaturation = -1; lastWater = -1; pendingGain = 0; return; }

            // Remember the item from before the click, since eating can use up or swap it
            long now = capi.World.ElapsedMilliseconds;
            if (capi.Input.InWorldMouseButton.Right) releasedAt = now;
            else if (now - releasedAt > 1000)
            {
                eatCode = HeldCode() ?? "";
                eatLiquid = HoldingLiquid();
            }

            var thirst = ThirstTree(player.Entity.WatchedAttributes);
            float water = thirst?.GetFloat("currentThirst") ?? 0;
            if (pendingGain == 0 && !capi.Input.InWorldMouseButton.Right && now - releasedAt > 1000) thirstBefore = water;

            float saturation = tree.GetFloat("currentsaturation");
            float gained = saturation - lastSaturation;
            bool ate = lastSaturation >= 0 && gained > 1;
            lastSaturation = saturation;

            float sip = thirst != null && lastWater >= 0 ? water - lastWater : 0;
            bool drank = sip > 1;
            lastWater = thirst != null ? water : -1;
            if (ate || drank) consumedAt = now;
            if (drank) drankAt = now;
            if (ate && config.ShowOnEating)
            {
                if (pendingGain == 0) pendingAt = now;
                pendingGain += gained;
            }

            CheckDrinking(drank ? sip : 0, ate || pendingGain > 0 || capi.World.ElapsedMilliseconds - foodMessageAt < 2000);

            // Wait briefly so the thirst value has time to update too
            if (pendingGain > 0 && now - pendingAt >= 500)
            {
                double? hydration = null;
                if (thirst != null && config.ShowHydrationOnEating) hydration = water - thirstBefore;
                SayFood(pendingGain, eatCode, eatLiquid, hydration);
                pendingGain = 0;
                thirstBefore = water;
            }
        }

        // Drinking without eating. Sips are added up and reported once you stop.
        void CheckDrinking(float sip, bool eating)
        {
            long time = capi.World.ElapsedMilliseconds;
            if (eating) { sipTotal = 0; return; }
            if (sip > 0)
            {
                // Anything that isn't a liquid in hand means you drank from a water source
                if (sipTotal == 0) drinkCode = eatLiquid || eatCode.Contains("portion") ? eatCode : "game:waterportion";
                sipTotal += sip;
                lastSip = time;
            }
            if (sipTotal == 0 || time - lastSip < 1500) return;

            if (config.ShowOnDrinking && sipTotal >= 20 && time >= nextDrinkLine)
            {
                var flavor = PickFlavor(config.Drinks, drinkCode);
                string text = (flavor.Text + " " + LineFor(config.Hydration, sipTotal)).Trim();
                if (text.Length > 0) Say(new List<(string Text, string Color)> { (text, flavor.Color) });
                nextDrinkLine = time + Math.Max(1, config.DrinkingSecondsBetween) * 1000L;
            }
            sipTotal = 0;
        }

        void SayFood(float gained, string code, bool liquid, double? hydration)
        {
            // Filling liquids such as milk or juice use the drink lines
            var flavor = liquid ? PickFlavor(config.Drinks, code) : PickFood(code);
            string fullness = LineFor(config.Fullness, gained);
            // Order: [Filling/NotFilling] [Notes] [Thirst]
            string text = (fullness + " " + flavor.Text).Trim();
            if (hydration != null) text = (text + " " + LineFor(config.Hydration, hydration.Value)).Trim();
            if (text.Length == 0) return;

            Say(new List<(string Text, string Color)> { (text, flavor.Color) });
            foodMessageAt = capi.World.ElapsedMilliseconds;
        }

        // Part 1, the note about the food. Both lists feed it:
        //  - the best "Foods" entry (longest "Match") and the best "FoodCategories" section
        //    (highest Priority, then longest item) are pooled, so neither list hides the other
        //  - a section with Priority 2 or more (raw, poisonous, pickled...) wins on its own
        //  - Priority 3 sections also add the matching "Foods" lines, such as "deathcap"
        //  - the "*" entry is used only when nothing else fits
        (string Text, string Color) PickFood(string code)
        {
            code = (code ?? "").ToLowerInvariant();
            var options = new List<(string Text, string Color)>();

            int foodLength = 0;
            var foodOptions = new List<(string Text, string Color)>();
            foreach (var group in config.Foods)
            {
                if (group?.Match == null || group.Messages == null) continue;
                string match = group.Match.Trim().ToLowerInvariant();
                if (match == "*" || match.Length == 0 || match.Length < foodLength || !code.Contains(match)) continue;
                if (match.Length > foodLength) { foodLength = match.Length; foodOptions.Clear(); }
                foreach (var message in group.Messages) foodOptions.Add((message, group.Color));
            }

            int catPriority = -1, catLength = 0;
            string catPiece = "";
            var catOptions = new List<(string Text, string Color)>();
            foreach (var category in config.FoodCategories)
            {
                if (category?.Items == null || category.Messages == null || category.Messages.Count == 0) continue;
                foreach (var item in category.Items)
                {
                    string piece = (item ?? "").Trim().ToLowerInvariant();
                    if (piece.Length == 0 || !code.Contains(piece)) continue;
                    if (category.Priority < catPriority || (category.Priority == catPriority && piece.Length < catLength)) continue;
                    if (category.Priority > catPriority || piece.Length > catLength)
                    {
                        catOptions.Clear();
                        catPriority = category.Priority; catLength = piece.Length; catPiece = piece;
                    }
                    foreach (var message in category.Messages) catOptions.Add((message, category.Color));
                }
            }

            options.AddRange(catOptions);
            if (catPriority < 2) options.AddRange(foodOptions);
            else if (catPriority >= 3)
            {
                foreach (var group in config.Foods)
                {
                    string match = group?.Match?.Trim().ToLowerInvariant();
                    if (string.IsNullOrEmpty(match) || match == "*" || group.Messages == null || !catPiece.Contains(match)) continue;
                    foreach (var message in group.Messages) options.Add((message, group.Color));
                }
            }

            if (catPriority < 0 && foodLength == 0) return PickFlavor(config.Foods, code);
            if (options.Count == 0) return ("", "");
            return Fresh(options, x => x.Text);
        }

        // Picks from the entries with the longest "Match" found in the item code
        (string Text, string Color) PickFlavor(List<FoodGroup> groups, string code)
        {
            int best = -1;
            var options = new List<(string Text, string Color)>();
            foreach (var group in groups)
            {
                if (group?.Match == null || group.Messages == null || group.Messages.Count == 0) continue;
                string match = group.Match.Trim().ToLowerInvariant();
                int score = match == "*" ? 0 : match.Length;
                if (score > 0 && !code.ToLowerInvariant().Contains(match)) continue;
                if (score < best) continue;
                if (score > best) { best = score; options.Clear(); }
                foreach (var message in group.Messages) options.Add((message, group.Color));
            }
            if (options.Count == 0) return ("", "");
            return Fresh(options, x => x.Text);
        }

        // Picks a line from the groups whose From/To range contains the value
        string LineFor(List<CueGroup> groups, double value)
        {
            var lines = new List<string>();
            foreach (var group in groups)
            {
                if (group?.Messages != null && value >= group.From && value < group.To) lines.AddRange(group.Messages);
            }
            return lines.Count > 0 ? Fresh(lines, x => x) : "";
        }

        string HeldCode() => CodeOf(capi.World.Player?.InventoryManager?.ActiveHotbarSlot?.Itemstack);

        bool HoldingLiquid()
        {
            var stack = capi.World.Player?.InventoryManager?.ActiveHotbarSlot?.Itemstack;
            return stack?.Collectible is ILiquidSource source && source.GetContent(stack) != null;
        }

        // For containers, the code of the liquid inside
        static string CodeOf(ItemStack stack)
        {
            if (stack?.Collectible is ILiquidSource source)
            {
                var content = source.GetContent(stack);
                if (content != null) return content.Collectible.Code.ToString();
            }
            return stack?.Collectible?.Code?.ToString();
        }
    }
}
