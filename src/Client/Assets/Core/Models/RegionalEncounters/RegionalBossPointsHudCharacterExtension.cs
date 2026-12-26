// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalBossPointsHudCharacterExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Character.ExtensionCharacterControllers;
using Assets.Core.Manager;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionalBossPointsHudCharacterExtension : CharacterExtensionBase<RegionalBossPointsHudCharacterExtensionDescription>
    {
        private readonly RegionalEncountersModelProvider _regionalEncountersModelProvider;

        // PORTED_RVA: 0x5e1afe8
        public RegionalBossPointsHudCharacterExtension(GameManager manager, BattleController battleController, CharacterController controller, RegionalBossPointsHudCharacterExtensionDescription description)
            : base(manager, battleController, controller, description)
        {
            _regionalEncountersModelProvider = _manager.Player.RegionalEncountersModelProvider;
        }

        // PORTED_RVA: 0x5e1b088
        protected override void OnActivate()
        {
            _regionalEncountersModelProvider.ActiveEncounterCompleted += OnActiveEncounterCompleted;
        }

        // PORTED_RVA: 0x5e1b118
        protected override void OnUpdate(double deltaTime)
        {
        }

        // PORTED_RVA: 0x5e1b11c
        private void OnActiveEncounterCompleted(EncountersStageDescription description, ValueTuple<string, string, int, double> encounterInfo)
        {
            if (description.ShowBossPoints && encounterInfo.Item3 > 0)
            {
                _controller.ShowQuestHud(string.Format("+{0}", encounterInfo.Item3), description.BossPointsSmallIcon);
            }
        }

        // PORTED_RVA: 0x5e1b1d0
        protected override void OnDeactivate()
        {
            _regionalEncountersModelProvider.ActiveEncounterCompleted -= OnActiveEncounterCompleted;
        }
    }
}
