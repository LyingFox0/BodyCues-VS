using System;
using System.Collections.Generic;

namespace BodyCues
{
    public class CueGroup
    {
        public string Need;
        public string Class = "";     // "", "hunter", "!hunter", etc.
        public double From = 0;
        public double To = 101;
        public string Color = "";
        public List<string> Messages = new List<string>();

        public CueGroup() { }
        public CueGroup(string need, double from, double to, params string[] messages)
        {
            Need = need; From = from; To = to; Messages = new List<string>(messages);
        }
    }

    public class FoodGroup
    {
        public string Match = "*";
        public string Color = "";
        public bool Alone = false;    // true = shown without the filling and thirst parts
        public List<string> Messages = new List<string>();

        public FoodGroup() { }
        public FoodGroup(string match, params string[] messages)
        {
            Match = match; Messages = new List<string>(messages);
        }
    }

    public class FoodCategory
    {
        public string Name = "";
        public int Priority = 0;
        public string Color = "";
        public List<string> Items = new List<string>();
        public List<string> Messages = new List<string>();

        public FoodCategory() { }
        public FoodCategory(string name, int priority, string color, string[] items, params string[] messages)
        {
            Name = name; Priority = priority; Color = color;
            Items = new List<string>(items); Messages = new List<string>(messages);
        }
    }

    // Settings saved to ModConfig/bodycues.json. Built-in text is in the Text*.cs files.
    public partial class CueConfig
    {
        // Timing and color
        public int MinSecondsBetween = 25;
        public int MaxSecondsBetween = 70;
        public int SecondsOnScreen = 5;
        public int IdleMinSecondsBetween = 60;  // idle thoughts ("always") use their own random timer
        public int IdleMaxSecondsBetween = 300;
        public string TextColor = "#FFFFFF";
        public double TextSize = 16;
        public double HeightAboveBottom = 160;  // raise this if text overlaps the bars
        public double RiseDistance = 40;        // 0 = fade only
        public double AnimationSeconds = 0.6;

        // Pause reminders after eating or drinking (seconds, 0 = off)
        public int HungerQuietSeconds = 120;
        public int ThirstQuietSeconds = 120;

        // Reactions
        public bool ShowOnDamage = true;
        public bool ShowOnEating = true;
        public bool ShowHydrationOnEating = true;
        public int NoteOnlyBelowFilling = 100;  // less satiety gained than this = show only the note (0 = off)
        public int NoteOnlyBelowThirst = 5;     // less thirst change than this = show only the note (0 = off)
        public bool SpecificFoodsAlone = true;  // foods with their own "Foods" entry show only that line
        public bool ShowOnDrinking = true;
        public int DrinkingSecondsBetween = 15;

        // Downed mod
        public bool ShowWhenDowned = true;
        public int DownedMinSecondsBetween = 10;
        public int DownedMaxSecondsBetween = 15;
        public bool ShowNearbyMessages = true;
        public double NearbyRadius = 15;

        // Butchering mod
        public bool ShowButchering = true;
        public int ButcheringSecondsBetween = 8;

        // Text lists
        public List<CueGroup> Cues;
        public List<CueGroup> Fullness;
        public List<FoodGroup> Foods;
        // How the parts of an eating message are joined; one is picked at random each time.
        // " " keeps the parts as separate sentences. The others replace the full stop between parts.
        public List<string> Joiners;
        public List<FoodCategory> FoodCategories;
        public List<CueGroup> Hydration;
        public List<FoodGroup> Drinks;

        // Adds new built-in sections to older configs without touching what's there
        public void AddExtras()
        {
            if (Drinks == null) Drinks = DefaultDrinks();
            if (Joiners == null) Joiners = new List<string> { " — ", "... ", ", ", " " };
            foreach (var food in ModFoods())
            {
                if (!Foods.Exists(f => string.Equals(f?.Match, food.Match, StringComparison.OrdinalIgnoreCase))) Foods.Add(food);
            }
            if (FoodCategories == null) FoodCategories = DefaultFoodCategories();
            foreach (var drink in ModDrinks())
            {
                if (!Drinks.Exists(d => string.Equals(d?.Match, drink.Match, StringComparison.OrdinalIgnoreCase))) Drinks.Add(drink);
            }
            var have = new HashSet<string>();
            foreach (var group in Cues) if (group?.Need != null) have.Add(group.Need.Trim().ToLowerInvariant());
            var added = ButcheringCues();
            added.AddRange(Defaults().FindAll(g => g.Need == "always"));
            foreach (var group in added) if (!have.Contains(group.Need)) Cues.Add(group);
        }
    }
}
