// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UsFxOnUsedFurnitureLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UsFxOnUsedFurnitureLocationActionView : LocationActionView<ICharacterAndTargetLocationAction, CharacterAnimationLocationActionViewDescription>
    {
        private readonly CharacterController _character;
        private readonly CharacterAnimatorController _characterAnimatorController;
        private readonly IUsedStructureController _usedStructure;

        // PORTED_RVA: 0x465bdcc
        public UsFxOnUsedFurnitureLocationActionView(GameManager manager, BattleController battleController, ICharacterAndTargetLocationAction action)
            : base(manager, battleController, action)
        {
            _character = BattleController.Characters[Action.Character];
            _characterAnimatorController = _character.CharacterContainer.AnimatorController;
            _usedStructure = (IUsedStructureController)BattleController.BuilderController.GetBuildingController((IBuilding)Action.Target);
            Action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x465c1a8
        protected override void OnInit()
        {
            base.OnInit();
            _usedStructure.StartFx();
            ProcessCharacterAnimation();
        }

        // PORTED_RVA: 0x465c274
        private void ProcessCharacterAnimation()
        {
            if (ViewDescription.RunAnimation)
            {
                Action.Character.CallAnimation(ViewDescription.Animation, ViewDescription.AnimationIndex, ViewDescription.Sound, ViewDescription.Fx);
            }
        }

        // PORTED_RVA: 0x465c190
        private void OnUpdate(double deltaTime)
        {
            _character.UpdateSpeed();
        }

        // PORTED_RVA: 0x465c360
        protected override void OnActionComplete(ILocationAction action)
        {
            _usedStructure.StopFx();
            _characterAnimatorController.StopActionStance(ViewDescription.ForceStopActionStance);
        }

        // PORTED_RVA: 0x465c42c
        protected override void OnDispose()
        {
            base.OnDispose();
            Action.OnUpdate -= OnUpdate;
        }
    }
}
