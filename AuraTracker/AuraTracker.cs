using System;
using System.Collections.Generic;
using System.Numerics;
using AuraTracker.controllers;
using AuraTracker.render;
using Coroutine;
using OriathHub;
using OriathHub.CoroutineEvents;
using OriathHub.Plugin;
using OriathHub.RemoteEnums;
using OriathHub.RemoteObjects.States;

namespace AuraTracker
{
    public sealed class AuraTracker : PluginBase
    {
        private const string SettingsFileName = "AuraTracker.settings.json";

        private AuraTrackerSettings settings = new();
        private readonly DpsTracker dpsTracker = new();
        private readonly MonsterCollector monsterCollector = new();
        private readonly PanelRenderer panelRenderer = new();
        private Vector2? defaultLargeMapCenter;

        public override string Name => "AuraTracker";

        public override string Description => "Displays monsters in a fixed list UI with health/ES bars, buffs, DPS tracking, and rarity-based prioritization.";

        public override string Author => "Skrip";

        public override string Version => "1.3.8.12";

        public override void OnEnable(bool isGameOpened)
        {
            settings = LoadSettings<AuraTrackerSettings>(SettingsFileName);

            StartCoroutine(OnAreaChange(), "AuraTracker.AreaChanged");
            this.defaultLargeMapCenter = null;
        }

        public override void OnDisable()
        {
            this.dpsTracker.Reset();
            this.defaultLargeMapCenter = null;
        }

        public override void SaveSettings()
        {
            SaveSettings(settings, SettingsFileName);
        }

        public override IEnumerable<PluginSetting> GetSettings()
        {
            return SettingsUiRenderer.GetSettings(settings);
        }

        public override void DrawUI()
        {
            if (Core.States.GameCurrentState != GameStateTypes.InGameState && Core.States.GameCurrentState != GameStateTypes.EscapeState)
            {
                return;
            }

            InGameState inGame = Core.States.InGameStateObject;
            if (!settings.DrawWhenGameInBackground && !Core.Process.Foreground)
            {
                return;
            }

            if (inGame.GameUi.IsSkillTreeOpen)
            {
                return;
            }

            if (this.IsMenuOpen(inGame))
            {
                return;
            }

            var overlaySize = new Vector2(Core.Overlay.Size.Width, Core.Overlay.Size.Height);
            var overlayCenter = overlaySize * 0.5f;

            List<MonsterCollector.MonsterSnapshot> monsters = this.monsterCollector.Collect(settings, inGame, overlayCenter);
            if (monsters.Count == 0)
            {
                return;
            }

            this.panelRenderer.Render(monsters, settings, this.dpsTracker, overlaySize);
        }

        private IEnumerator<Wait> OnAreaChange()
        {
            for (; ; )
            {
                yield return new Wait(RemoteEvents.AreaChanged);
                this.dpsTracker.Reset();
                this.defaultLargeMapCenter = null;
            }
        }

        private bool IsMenuOpen(InGameState inGame)
        {
            var largeMap = inGame.GameUi.LargeMap;
            var currentCenter = largeMap.Center;

            if (!this.defaultLargeMapCenter.HasValue)
            {
                this.defaultLargeMapCenter = currentCenter;
                return false;
            }

            const float menuThreshold = 0.00005f;
            var delta = Math.Abs(currentCenter.X - this.defaultLargeMapCenter.Value.X);

            if (delta >= menuThreshold)
            {
                return true;
            }

            this.defaultLargeMapCenter = currentCenter;
            return false;
        }
    }
}
