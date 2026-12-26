// PORTED_CLASS: Assets.Core.Models.Effect.Views.RevivalEffectView
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Gui.MainUI.HealthBar;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Effect.Views.ViewDescriptions;

namespace Assets.Core.Models.Effect.Views
{
    public class RevivalEffectView : EffectViewBase<IEffect, EffectViewDescription>
    {
        private readonly TweenAnimatedImageViewController _reviveViewController;
        private readonly InventoryViewModel _inventoryModelView;
        private bool _showMarkIcon;

        // PORTED_RVA: 0x5df7a88
        public RevivalEffectView(EffectViewDescription description, GameManager manager, CharacterController characterController, IEffect effect)
            : base(description, manager, characterController, effect)
        {
            if (CharacterController.Model == Manager.Player.Character
                && Manager.GameSceneManager.CurrentScene.GetSceneController() is BattleController battleController)
            {
                _inventoryModelView = Manager.InventoryViewModel;
                TweenAnimatedImageContainer reviveIcon = battleController.BattleUiController.Container.MainUiController.ReviveIcon;
                if (reviveIcon != null)
                {
                    _reviveViewController = new TweenAnimatedImageViewController(reviveIcon);
                    _showMarkIcon = true;
                }
            }
        }

        // PORTED_RVA: 0x5df7c40
        public override void Update(float deltaTime)
        {
            if (_showMarkIcon && !_inventoryModelView.IsOpened.Item)
            {
                _showMarkIcon = false;
                _reviveViewController.Show(IsAnyDialogOpen());
            }
        }

        // PORTED_RVA: 0x5df7cc8
        private bool IsAnyDialogOpen()
        {
            DialogModelView dialogModelView = Manager.ModelView.DialogsModel;
            return dialogModelView.OpenedOverlayDialogsCount > 0
                || !string.IsNullOrEmpty(dialogModelView.CurrentDialogId)
                || !string.IsNullOrEmpty(dialogModelView.CurrentOverlayDialogId)
                || dialogModelView.PreinitializedDialogsModelView.IsShown;
        }

        // PORTED_RVA: 0x5df7d4c
        public override void Dispose()
        {
            _reviveViewController?.Hide();
        }
    }
}
