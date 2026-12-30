using System.Numerics;
using OriathHub.Plugin;
using OriathHub.RemoteEnums;
using ChipColorOverride = AuraTracker.AuraTrackerSettings.ChipColorOverride;

namespace AuraTracker.render;

internal static class SettingsUiRenderer
{
    public static IEnumerable<PluginSetting> GetSettings(AuraTrackerSettings settings)
    {
        yield return new SwitchSetting("General", "Draw when game is in the background",
            settings.DrawWhenGameInBackground, value => settings.DrawWhenGameInBackground = value);
        yield return new SliderSetting("General", "Screen range", settings.ScreenRangePx, 100f, 3000f,
            value => settings.ScreenRangePx = value) { Step = 5, Unit = " px" };
        yield return new SliderSetting("General", "Maximum enemies", settings.MaxEnemies, 1, 12,
            value => settings.MaxEnemies = value);
        yield return new ChoiceSetting("General", "Minimum rarity", (int)settings.MinRarityToShow,
            ["Normal", "Magic", "Rare", "Unique"], value => settings.MinRarityToShow = (Rarity)value);

        yield return new SliderSetting("List layout", "Left anchor X", settings.LeftAnchor.X, -4000f, 4000f,
            value => settings.LeftAnchor.X = value) { Step = 1, Unit = " px" };
        yield return new SliderSetting("List layout", "Left anchor Y", settings.LeftAnchor.Y, -4000f, 4000f,
            value => settings.LeftAnchor.Y = value) { Step = 1, Unit = " px" };
        yield return new SliderSetting("List layout", "Entry spacing", settings.EntrySpacing, 0f, 80f,
            value => settings.EntrySpacing = value) { Step = 0.5, Unit = " px" };
        yield return new SliderSetting("List layout", "Space between bar and buffs", settings.BarToBuffSpacing, 0f, 40f,
            value => settings.BarToBuffSpacing = value) { Step = 0.5, Unit = " px" };
        yield return new SliderSetting("List layout", "Panel width", settings.PanelWidth, 120f, 1600f,
            value => settings.PanelWidth = value) { Step = 1, Unit = " px", Hint = "Also sets the width of the health bars." };
        yield return new SliderSetting("List layout", "Maximum list height", settings.MaxListHeight, 0f, 8000f,
            value => settings.MaxListHeight = value) { Step = 5, Unit = " px", Hint = "Use 0 for the full overlay height." };
        yield return new SliderSetting("List layout", "Right margin", settings.PanelRightSafeMargin, 0f, 120f,
            value => settings.PanelRightSafeMargin = value) { Step = 0.5, Unit = " px" };

        yield return new ColorSetting("Health bar", "Bar background", settings.BarBg, value => settings.BarBg = value);
        yield return new ColorSetting("Health bar", "HP fill", settings.BarHpFill, value => settings.BarHpFill = value);
        yield return new ColorSetting("Health bar", "ES fill", settings.BarEsFill, value => settings.BarEsFill = value);
        yield return new SliderSetting("Health bar", "Bar height", settings.BarSize.Y, 1f, 600f,
            value => settings.BarSize.Y = value) { Step = 1, Unit = " px" };
        yield return new SwitchSetting("Health bar", "Show HP as a percentage", settings.ShowHpPercent,
            value => settings.ShowHpPercent = value);

        yield return new SliderSetting("Buffs", "Buff padding", settings.BuffPad, 0f, 16f,
            value => settings.BuffPad = value) { Step = 0.5, Unit = " px" };
        yield return new SliderSetting("Buffs", "Maximum buffs per enemy", settings.MaxBuffsPerEnemy, 1, 30,
            value => settings.MaxBuffsPerEnemy = value);
        yield return new SwitchSetting("Buffs", "Show buff durations", settings.ShowDurations,
            value => settings.ShowDurations = value);
        yield return new SliderSetting("Buffs", "Background opacity", settings.BuffBgAlpha, 0f, 1f,
            value => settings.BuffBgAlpha = value) { Step = 0.01 };
        yield return new SliderSetting("Buffs", "Text scale", settings.BuffTextScale, 0.5f, 2f,
            value => settings.BuffTextScale = value) { Step = 0.01 };

        yield return new SwitchSetting("DPS", "Show DPS per enemy", settings.ShowDps, value => settings.ShowDps = value);
        yield return new SwitchSetting("DPS", "Show overall DPS header", settings.ShowOverallDps,
            value => settings.ShowOverallDps = value);
        yield return new SliderSetting("DPS", "DPS smoothing", settings.DpsSmoothingSeconds, 0.1f, 5f,
            value => settings.DpsSmoothingSeconds = value) { Step = 0.05, Unit = " s" };
        yield return new ColorSetting("DPS", "DPS text color", settings.DpsTextColor, value => settings.DpsTextColor = value);

        yield return new SliderSetting("Chip colors", "Color seed", settings.ChipColorSeed, 0, 1000,
            value => settings.ChipColorSeed = value) { Hint = "The same seed gives each buff the same color across sessions." };
        yield return new TableSetting<ChipColorOverride>("Chip colors", "Color overrides",
            [TableColumn.Text("Buff name", required: true), TableColumn.Color("Color")],
            settings.ChipOverrides,
            new ChipColorOverride(),
            item => [item.Match, item.Color],
            cells => new ChipColorOverride { Match = (string)cells[0], Color = (Vector4)cells[1] },
            overrides => settings.ChipOverrides = overrides)
        {
            Hint = "Enter the buff name without stacks or timers. All chips use the buff background opacity."
        };

        yield return new SwitchSetting("Visuals", "Panel shadow", settings.FancyPanelShadow, value => settings.FancyPanelShadow = value);
        yield return new SwitchSetting("Visuals", "Rarity stripe", settings.FancyRarityStripe, value => settings.FancyRarityStripe = value);
        yield return new SliderSetting("Visuals", "Shadow size", settings.PanelShadowSize, 0f, 40f,
            value => settings.PanelShadowSize = value) { Step = 0.5, Unit = " px" };
        yield return new SliderSetting("Visuals", "Shadow opacity", settings.PanelShadowAlpha, 0f, 1f,
            value => settings.PanelShadowAlpha = value) { Step = 0.01 };
        yield return new SwitchSetting("Visuals", "Bar gloss", settings.FancyBarGloss, value => settings.FancyBarGloss = value);
        yield return new SwitchSetting("Visuals", "Bar inner border", settings.FancyBarInnerBorder, value => settings.FancyBarInnerBorder = value);
        yield return new SwitchSetting("Visuals", "ES divider", settings.FancyEsDivider, value => settings.FancyEsDivider = value);
        yield return new SliderSetting("Visuals", "ES divider opacity", settings.EsDividerAlpha, 0f, 1f,
            value => settings.EsDividerAlpha = value) { Step = 0.01 };
        yield return new SliderSetting("Visuals", "Bar corner radius", settings.BarCornerRadius, 0f, 12f,
            value => settings.BarCornerRadius = value) { Unit = " px" };
        yield return new SliderSetting("Visuals", "Bar inner border opacity", settings.BarInnerBorderAlpha, 0f, 1f,
            value => settings.BarInnerBorderAlpha = value) { Step = 0.01 };
        yield return new SwitchSetting("Visuals", "Chip gloss", settings.FancyChipGloss, value => settings.FancyChipGloss = value);
        yield return new SliderSetting("Visuals", "Chip corner radius", settings.ChipCornerRadius, 0f, 12f,
            value => settings.ChipCornerRadius = value) { Unit = " px" };
        yield return new SliderSetting("Visuals", "Chip gloss opacity", settings.ChipGlossAlpha, 0f, 1f,
            value => settings.ChipGlossAlpha = value) { Step = 0.01 };

        yield return new SwitchSetting("List background", "Show panel background", settings.ShowPanelBackground,
            value => settings.ShowPanelBackground = value);
        yield return new ColorSetting("List background", "Panel background color", settings.PanelBg, value => settings.PanelBg = value);
        yield return new ColorSetting("List background", "Panel border color", settings.PanelBorder, value => settings.PanelBorder = value);
        yield return new SliderSetting("List background", "Horizontal padding", settings.PanelPadding.X, 0f, 40f,
            value => settings.PanelPadding.X = value) { Step = 0.5, Unit = " px" };
        yield return new SliderSetting("List background", "Vertical padding", settings.PanelPadding.Y, 0f, 40f,
            value => settings.PanelPadding.Y = value) { Step = 0.5, Unit = " px" };
        yield return new SliderSetting("List background", "Panel corner radius", settings.PanelCornerRadius, 0f, 16f,
            value => settings.PanelCornerRadius = value) { Unit = " px" };
    }
}
