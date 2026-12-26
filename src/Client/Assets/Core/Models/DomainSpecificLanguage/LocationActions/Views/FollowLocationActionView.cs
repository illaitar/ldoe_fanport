// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.FollowLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class FollowLocationActionView : LocationActionView<ICharacterLocationAction, FollowLocationActionViewDescription>
    {
        private readonly CharacterController _character;

        // PORTED_RVA: 0x4609708
        public FollowLocationActionView(GameManager manager, BattleController battleController, ICharacterLocationAction action)
            : base(manager, battleController, action)
        {
            _character = BattleController.Characters[Action.Character];
            _character.CharacterContainer.AnimatorController.SetTool(null);
            _character.UpdateCurrentWeapon(false, true, false);
            if (ViewDescription.OverrideMoveMode != -1)
            {
                _character.CharacterContainer.AnimatorController.SetMoveModes(ViewDescription.OverrideMoveMode, 4);
            }
            Action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x46099e4
        private void OnUpdate(double deltaTime)
        {
            _character.UpdateSpeed();
        }

        // PORTED_RVA: 0x46099fc
        private void Detach()
        {
            Action.OnUpdate -= OnUpdate;
        }

        // PORTED_RVA: 0x4609af0
        protected override void OnActionComplete(ILocationAction action)
        {
            Detach();
            _character.Model.ClearDpadSpeed();
            _character.UpdateSpeed();
        }

        // PORTED_RVA: 0x4609b2c
        protected override void OnDispose()
        {
            Detach();
            base.OnDispose();
        }
    }
}
