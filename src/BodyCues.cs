using System;
using System.Collections.Generic;
using Vintagestory.API.Client;
using Vintagestory.API.Common;

namespace BodyCues
{
    // Startup, chat commands and config loading
    public partial class BodyCuesSystem : ModSystem
    {
        const string ConfigFile = "bodycues.json";
        CueConfig config;
        ICoreClientAPI capi;
        CueHud hud;
        readonly Random rand = new Random();
        public override bool ShouldLoad(EnumAppSide side) => side == EnumAppSide.Client;

        public override void StartClientSide(ICoreClientAPI api)
        {
            capi = api;
            hud = new CueHud(api, () => config);
            LoadConfig();
            api.ChatCommands.Create("bodycues")
                .WithDescription("Body Cues")
                .BeginSubCommand("reload")
                    .WithDescription("Reload bodycues.json")
                    .HandleWith(args =>
                    {
                        string error = LoadConfig();
                        if (error != null) return TextCommandResult.Error("Could not read " + ConfigFile + ": " + error);
                        wait = 2;
                        return TextCommandResult.Success("Body Cues reloaded.");
                    })
                .EndSubCommand()
                .BeginSubCommand("test")
                    .WithDescription("Show a test line right now")
                    .HandleWith(args =>
                    {
                        Say(new List<(string Text, string Color)> { ("Body Cues is working.", "") });
                        return TextCommandResult.Success("Test line shown above the hotbar for a few seconds.");
                    })
                .EndSubCommand()
                .BeginSubCommand("item")
                    .WithDescription("Show the code of the held item, for food matching")
                    .HandleWith(args => TextCommandResult.Success(HeldCode() ?? "You aren't holding anything."))
                .EndSubCommand();
            api.Event.RegisterGameTickListener(Tick, 1000);
            api.Event.RegisterGameTickListener(CheckEating, 100);
            api.Event.RegisterGameTickListener(CheckDamage, 100);
            api.Event.RegisterGameTickListener(CheckButchering, 100);
        }

        // Returns null on success. A broken file is left untouched so edits aren't lost.
        string LoadConfig()
        {
            try
            {
                var loaded = capi.LoadModConfig<CueConfig>(ConfigFile);
                bool isNew = loaded == null;
                if (isNew) loaded = new CueConfig();
                if (loaded.Cues == null) loaded.Cues = CueConfig.Defaults();
                if (loaded.Fullness == null) loaded.Fullness = CueConfig.DefaultFullness();
                if (loaded.Foods == null) loaded.Foods = CueConfig.DefaultFoods();
                if (loaded.Hydration == null) loaded.Hydration = CueConfig.DefaultHydration();
                loaded.AddExtras();
                config = loaded;
                if (isNew) capi.StoreModConfig(config, ConfigFile);
                return null;
            }
            catch (Exception e)
            {
                if (config == null) config = new CueConfig
                {
                    Cues = CueConfig.Defaults(),
                    Fullness = CueConfig.DefaultFullness(),
                    Foods = CueConfig.DefaultFoods(),
                    Hydration = CueConfig.DefaultHydration()
                };
                if (config.FoodCategories == null) config.AddExtras();
                capi.Logger.Error("[bodycues] Could not read {0}: {1}", ConfigFile, e.Message);
                return e.Message;
            }
        }

        public override void Dispose()
        {
            hud?.TryClose();
            hud?.Dispose();
        }
    }
}
