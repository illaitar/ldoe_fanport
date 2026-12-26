// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.StartSiegeC4LocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Extensions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class StartSiegeC4LocationActionView : LocationActionView<StartSiegeC4LocationAction, SimpleLocationActionViewDescription>
    {
        private readonly CharacterController _character;

        // PORTED_RVA: 0x4651f28
        public StartSiegeC4LocationActionView(GameManager manager, BattleController battleController, StartSiegeC4LocationAction action) : base(manager, battleController, action)
        {
            _character = battleController.Characters[action.Character];
            OnStart();
        }

        // PORTED_RVA: 0x465204c
        private void OnStart()
        {
            if (Action.Tool == null)
            {
                Action.OnComplete -= OnActionComplete;
                OnDispose();
                return;
            }
            _character.CharacterContainer.AnimatorController.Gather(Action.Tool.Description);
            Vector3 direction = (BattleController.BuilderController.GetBuildingController(Action.Building, Action.Building.X, Action.Building.Y).Container.UseTransform.position - _character.Model.Position).normalized;
            _character.Model.SetRotation(direction.RotationVector(), true);
            Action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x4652424
        private void OnUpdate(double deltaTime)
        {
            _character.UpdateSpeed();
        }

        // PORTED_RVA: 0x465243c
        protected override void OnActionComplete(ILocationAction action)
        {
            if (Action.IsCanceled)
            {
                _character.CharacterContainer.AnimatorController.StopToolWork();
                _character.CharacterContainer.AnimatorController.StopActionStance(true);
            }
            _character.CharacterContainer.AnimatorController.SetTool(null);
        }

        // PORTED_RVA: 0x46524d0
        protected override void OnDispose()
        {
            Action.OnUpdate -= OnUpdate;
            base.OnDispose();
        }
    }
}
