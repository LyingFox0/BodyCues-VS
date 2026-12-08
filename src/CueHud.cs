using System;
using Vintagestory.API.Client;

namespace BodyCues
{
    // Text above the hotbar: it rises while fading in, then fades out.
    // It only uses the game's normal GUI text, rebuilt in small steps to animate.
    public class CueHud : HudElement
    {
        const float StepSeconds = 0.03f;

        readonly System.Func<CueConfig> settings;
        string text;
        double[] color;
        float age;           // seconds since the text appeared
        float leaving = -1;  // seconds since it started fading out, or -1
        float sinceStep;
        double shownAlpha = -1;
        double shownDrop = -1;

        public CueHud(ICoreClientAPI capi, System.Func<CueConfig> settings) : base(capi)
        {
            this.settings = settings;
        }

        public override string ToggleKeyCombinationCode => null;
        public override bool Focusable => false;
        public override bool ShouldReceiveMouseEvents() => false;

        public void Show(string newText, double[] newColor)
        {
            text = newText;
            color = newColor;
            age = 0;
            leaving = -1;
            shownAlpha = -1;
            Redraw();
            TryOpen();
        }

        // Starts the fade out
        public void Hide()
        {
            if (IsOpened() && leaving < 0) leaving = 0;
        }

        public override void OnRenderGUI(float deltaTime)
        {
            age += deltaTime;
            sinceStep += deltaTime;
            if (leaving >= 0)
            {
                leaving += deltaTime;
                if (leaving >= Duration) { TryClose(); return; }
            }
            if (sinceStep >= StepSeconds) Redraw();
            base.OnRenderGUI(deltaTime);
        }

        float Duration => Math.Max(0.01f, (float)settings().AnimationSeconds);

        void Redraw()
        {
            sinceStep = 0;
            var config = settings();

            double appear = Math.Min(1, age / Duration);
            double eased = 1 - Math.Pow(1 - appear, 3);
            double alpha = eased;
            if (leaving >= 0) alpha *= Math.Max(0, 1 - leaving / Duration);
            double drop = Math.Round((1 - eased) * config.RiseDistance);

            // Nothing changed, so keep the current text
            if (alpha == shownAlpha && drop == shownDrop) return;
            shownAlpha = alpha;
            shownDrop = drop;

            var dialog = ElementBounds.Fixed(EnumDialogArea.CenterBottom, 0, drop - config.HeightAboveBottom, 700, 50);
            var textBounds = ElementBounds.Fixed(0, 0, 700, 50);
            var font = CairoFont.WhiteSmallText()
                .WithFontSize((float)config.TextSize)
                .WithColor(new double[] { color[0], color[1], color[2], alpha })
                .WithOrientation(EnumTextOrientation.Center)
                .WithStroke(new double[] { 0, 0, 0, 0.8 * alpha }, 2);

            SingleComposer?.Dispose();
            SingleComposer = capi.Gui.CreateCompo("bodycues", dialog)
                .AddStaticText(text, font, textBounds)
                .Compose();
        }
    }
}
