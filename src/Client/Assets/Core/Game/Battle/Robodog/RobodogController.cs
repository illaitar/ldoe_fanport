// PORTED_CLASS: Assets.Core.Game.Battle.Robodog.RobodogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Ecs.System;
using Assets.Core.Models.Pets;
using Assets.Core.Models.Resources;

namespace Assets.Core.Game.Battle.Robodog
{
    public class RobodogController : Character.CharacterController
    {
        private bool _energyStatusAttached;
        private RobodogModel _robodog;
        private StackBehavioursSystem _stackBehavioursSystem;

        // PORTED_RVA: 0x4a79d70
        protected override void OnInit()
        {
            base.OnInit();
            if (CharacterContainer.NeckTransform != null)
            {
                _battleController.BattleUiController.FollowStats.AttachRobodog(CharacterContainer.NeckTransform);
                _energyStatusAttached = true;
            }
            _robodog = _manager.Player.RobodogModel;
            _robodog.EnergyResource.AmountChanged += OnEnergyAmountChanged;
            _stackBehavioursSystem = _battleController.StackBehavioursSystem;
            _stackBehavioursSystem.RegisterInventories(Model.DragBox);
            _stackBehavioursSystem.RegisterInventories(Model.Inventories);
        }

        // PORTED_RVA: 0x4a79f0c
        public override void Dispose()
        {
            if (_energyStatusAttached)
            {
                _battleController.BattleUiController.FollowStats.DetachRobodog();
                _energyStatusAttached = false;
            }
            if (_robodog != null)
            {
                _robodog.EnergyResource.AmountChanged -= OnEnergyAmountChanged;
                _robodog = null;
            }
            if (_stackBehavioursSystem != null)
            {
                _stackBehavioursSystem.UnregisterInventories(Model.DragBox);
                _stackBehavioursSystem.UnregisterInventories(Model.Inventories);
                _stackBehavioursSystem = null;
            }
            base.Dispose();
        }

        // PORTED_RVA: 0x4a7a040
        private void OnEnergyAmountChanged(IResource resource, double oldValue, double newValue)
        {
            if (oldValue > 0.0 && newValue <= 0.0)
            {
                _manager.SoundManager.PlaySound(_robodog.OutOfEnergySound, CharacterContainer.Transfrom);
            }
        }

        // PORTED_RVA: 0x4a7a08c
        public RobodogController()
        {
        }
    }
}
