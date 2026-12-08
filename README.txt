BODY CUES - EDITING YOUR TEXT

File:  VintagestoryData/ModConfig/bodycues.json
       (created the first time you load a world with the mod)

After saving, type  .bodycues reload  in chat (note the dot).

ADD A LINE: add it to a "Messages" list, in quotes, with commas between lines.

ADD A GROUP: copy this, paste it inside "Cues": [ ... ], and edit it.
Put a comma between groups.

    {
      "Need": "hunger",
      "From": 0,
      "To": 20,
      "Messages": [
        "I'd eat just about anything.",
        "Is that bread I smell? No..."
      ]
    }

A group is used when the value is at least From and less than To.

NEED        VALUE
(Butchering needs are listed further down.)
hunger      0-100 percent (low = hungry)
health      0-100 percent (low = hurt)
thirst      0-100 percent (needs a thirst mod)
bodytemp    degrees C (37 is normal)
wetness     0-100 percent (high = wet)
stability   0-100 percent temporal stability
damage      shown when hit; range is health percent left
downed      shown while downed (Downed mod); use From 0, To 101
found       you come near a downed player; use From 0, To 101
hope        you are downed and someone is near; use From 0, To 101
always      random thoughts at any time (use From 0, To 101)

TIMING (top of the file, in seconds)
MinSecondsBetween, MaxSecondsBetween, SecondsOnScreen
(long lines stay up longer than SecondsOnScreen, about 14 letters a second)
IdleMinSecondsBetween (60), IdleMaxSecondsBetween (300): idle
("always") thoughts have their own random timer. Needs keep using
MinSecondsBetween / MaxSecondsBetween, and a real need always goes first.

TEXT SIZE, POSITION AND ANIMATION
    "TextSize": 16,
    "HeightAboveBottom": 160,   raise this if text overlaps the bars
    "RiseDistance": 40,         0 = fade only
    "AnimationSeconds": 0.6

COLORS (hex codes, "#RRGGBB")
"TextColor" at the top sets the color for all lines:
    "TextColor": "#FFFFFF",
"Color" inside a group overrides it for that group:
    "Color": "#FF6060",
Leave "Color" as "" to use TextColor.
White #FFFFFF   Red #FF6060     Orange #FFB347  Yellow #FFE66D
Green #8FD97A   Blue #7EC8FF    Purple #C9A0FF  Gray #BBBBBB
Older config files keep working. To get every new built-in line, rename
your file and load a world to make a fresh one, then copy your edits over.

DAMAGE LINES
A line is shown every time you lose health (including starving etc).
Turn this off with  "ShowOnDamage": false

    {
      "Need": "damage",
      "From": 0,
      "To": 101,
      "Color": "#FF6060",
      "Messages": [ "Ouch!", "Watch it!" ]
    }

DOWNED LINES (optional, needs the "Downed" mod by SiiMeR)
While downed, only "downed" groups are shown.
    "ShowWhenDowned": true,
    "DownedMinSecondsBetween": 10,
    "DownedMaxSecondsBetween": 15

NEARBY PLAYERS (needs the "Downed" mod)
    "ShowNearbyMessages": true,
    "NearbyRadius": 15

EATING MESSAGES  (parts joined in this order)
[Filling/NotFilling] [Notes] [Thirst]
"Foods" and "FoodCategories" both write the Notes part.
"Joiners" decides how the parts are joined, picked at random each time.
" " keeps separate sentences; the others replace the full stop between
parts, e.g.  " — "   "... "   ", "   Add, remove or repeat entries to
change how often each is used. The result reads more like one thought:
    That should hold me for a bit — warm and satisfying... my throat's better
A food that has its own "Foods" entry (cranberry, bread...) shows only
the Notes part (its own lines plus its section's lines):
    "SpecificFoodsAlone": true
Set it to false to use all three parts for every food.
Poisonous foods (Priority 3) also show only the Notes part.
Any food that barely fills you, or barely changes your thirst, also
shows only the Notes part:
    "NoteOnlyBelowFilling": 100,   satiety gained (0 = off)
    "NoteOnlyBelowThirst": 5       thirst change (0 = off) To choose per
food, set  "Alone": true  on a "Foods" entry.
"Fullness" = Filling/NotFilling part (first). From/To is the satiety gained.
    { "From": 0, "To": 100, "Messages": [ "That didn't feel filling.." ] }

"Foods" = Notes part (second). "Match" is any piece of the item code.
    { "Match": "cranberry", "Color": "", "Messages": [ "It's tart." ] }
The longest match wins. "*" is used when nothing else matches.
Hold an item and type  .bodycues item  to see its code.
Turn off with  "ShowOnEating": false

FOOD CATEGORIES
"FoodCategories" sorts foods into named sections, each with "Items",
"Color" and "Messages". To move or add a food, put a piece of its code
in that section's "Items".
"Priority":  3 = poisonous/strange (always wins, adds its "Foods" lines)
             2 = replaces "Foods" entries (raw, pickled, breaded...)
             0-1 = mixed in with the best matching "Foods" entry
Highest priority wins, then the longest matching piece.
Mushrooms hidden inside cooked meals or pies can't be detected.

SECTIONS AND THEIR ITEMS
MUSHROOMS - Poisonous
  bitterbolete, devilbolete, flyagaric, deathcap, earthball,
  golddropmilkcap, jackolantern, devilstooth, elfinsaddle,
  foolsconecap, laughingjim, sickener, pinkbonnet, funeralbell,
  destroyingangel

MUSHROOMS - Psychedelic
  bluemeanie, goldcap, libertycap, wavycap

MUSHROOMS - Safe to eat
  mushroom-, orangeoakbolete, kingbolete, chanterelle, blacktrumpet,
  puffball, morel, shiitake, oyster, reishi

FRUIT - Fresh
  fruit-

FRUIT - Dried and candied
  dryfruit, driedfruit, candiedfruit, fruitleather, fruitbar

VEGETABLES - Fresh and cooked
  vegetable-, cookedveggie, cookedvegetable, choppedvegetable,
  cookedchoppedvegetable, bambooshoot, driedseaweed

VEGETABLES - Pickled
  pickledvegetable, pickledlegume

GRAINS, FLOUR AND DOUGH - Uncooked
  grain-, flour-, dough-, plaindough, plaindoughball, acorndoughball,
  acornpowder, breadcrumbs, soyprep, gelatin, breadstarter

GRAINS - Roasted and baked
  roastedgrain, bread, muffin, pasta, dumpling, stuffedpepper

MEAT - Raw
  redmeat-raw, bushmeat-raw, poultry-raw

MEAT - Cooked and cured
  redmeat, bushmeat, poultry, agedmeat, primemeat, offal

FISH AND SEAFOOD - Raw
  fish-raw, fishchunk-raw

FISH AND SEAFOOD - Prepared
  fish-, fishchunk, fermentedfish, fishnugget, gelatinfish, sushi

SAUSAGES
  sausage

NUGGETS AND BREADED FOOD
  nugget, breadedmushroom, breadedvegetable, breadedball,
  acornbreadedmushroom, acornbreadedvegetable, acornbreadedball

EGGS
  egg-, limeegg

DAIRY
  cheese, butter-, game:butter, cottagecheese, yogurt

NUTS, SEEDS AND LEGUMES
  nut-, treeseed, peanut, legume-

ACORN FOODS
  acornberrybread, acornhardtack, acornpasta, acorndumpling,
  acornmuffin, acornstuffedpepper, acornbreadcrumbs, acorns-roasted,
  acornbreadedfishnugget, acornbreadedmeatnugget, acornportion

TRAIL AND PRESERVED FOOD
  pemmican, trailmix, hardtack, smoked, cured

SWEETS, HONEY AND FAT
  honeycomb, candy, gozinaki, fat-, lard

PIES AND MEALS
  pie-, -meal, bowl-, crock

INSECTS
  insect-, grub, termite

THIRST PART (needs Hydrate or Diedrate)
"Hydration" = Thirst part (third). From/To is the thirst gained (can be negative).
    { "From": 5, "To": 150, "Messages": [ "A little refreshing." ] }
Turn off with  "ShowHydrationOnEating": false

QUIET TIME AFTER EATING OR DRINKING (seconds, 0 = off)
    "HungerQuietSeconds": 120,    after eating or drinking
    "ThirstQuietSeconds": 120     after drinking

BUTCHERING (needs the Butchering mod)
Needs: carry, skinning, bledout, butchering, rotten, smoking
"Class": "hunter" = hunters only, "!hunter" = everyone else, "" = all.
"Class" works on any group.
    "ShowButchering": true,  "ButcheringSecondsBetween": 8

DRINKING (needs Hydrate or Diedrate)
"Drinks" works like "Foods", matching the liquid's code.
Filling liquids such as milk or juice use these lines too.
    "ShowOnDrinking": true,  "DrinkingSecondsBetween": 15

MOD FOODS
Entries for Butchering and Expanded Foods are added automatically.
To silence one, keep its "Match" and set "Messages": []

UPDATING TEXT
Your bodycues.json keeps its own lines. To get newly written built-in text,
rename that file, load a world, then copy your own edits into the new one.

TIPS
- Type  .bodycues test  to check that text can appear.
- A double quote inside a line must be written as \"
- To start over, delete bodycues.json and reload.
- Sharing a text pack: send others your bodycues.json.

FOR CODERS (src folder)
Config.cs          settings and data types
Text*.cs           all built-in lines
TextFoodCategories.cs  food sections and extra liquids
BodyCues.cs        startup and config loading
Needs.cs           random reminders
Eating.cs, Damage.cs, Downed.cs, Butchering.cs    reactions
Display.cs         picking a line
CueHud.cs          drawing and animating text
