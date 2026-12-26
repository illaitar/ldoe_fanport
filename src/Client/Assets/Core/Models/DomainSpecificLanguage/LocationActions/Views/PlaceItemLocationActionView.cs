// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.PlaceItemLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class PlaceItemLocationActionView : LocationActionView<PlaceItemLocationAction, PlaceItemLocationActionViewDescription>
    {
        private CharacterAnimatorController _animator;
        private TankHeartController _poolItemController;

        // PORTED_RVA: 0x463e6e0
        public PlaceItemLocationActionView(GameManager manager, BattleController battleController, PlaceItemLocationAction action)
            : base(manager, battleController, action)
        {
            CharacterController characterController = BattleController.Characters[Action.Character];
            _animator = characterController.CharacterContainer.AnimatorController;
            _poolItemController = Manager.CacheManager.Take<TankHeartController>(CacheType.Object, ViewDescription.CachedItemId);
            _poolItemController.Init(Manager);
            _poolItemController.Container.HearTransform.SetParent(characterController.CharacterContainer.AnimatorController.RightPalmTransform, false);
            _poolItemController.Container.StickTransform.SetParent(characterController.CharacterContainer.AnimatorController.LeftPalmTransform, false);
            _animator.PlaceTankHeart();
            Manager.ModelView.DialogsModel.Dialogs.HideDialog();
        }

        // PORTED_RVA: 0x463e93c
        protected override void OnActionComplete(ILocationAction action)
        {
            _animator.StopActionStance();
            _poolItemController.Dispose();
            Manager.CacheManager.Release(_poolItemController);
        }
    }
}
