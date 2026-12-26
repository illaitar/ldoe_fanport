// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Tutorial.TutorialDialogNotifObserver
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Tutorial
{
    public class TutorialDialogNotifObserver : global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Tutorial.TutorialNotifObserver
    {
        private global::UnityEngine.Coroutine _coroutine;

        // PORTED_RVA: 0x4bd6f30
        public TutorialDialogNotifObserver(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController controller, global::Assets.Core.Game.Battle.Character.CharacterController characterController, string boolFlagId, global::System.Collections.Generic.IDictionary<string, object> param)
            : base(manager, controller, characterController, boolFlagId, param)
        {
        }

        // PORTED_RVA: 0x4bd709c
        protected override void OnChanged()
        {
            _coroutine = _manager.StartCoroutine(DetectDialog());
        }

        // PORTED_RVA: 0x4bd70e0
        private global::System.Collections.IEnumerator DetectDialog()
        {
            global::Assets.Core.Game.Dialogs.DialogsController dialogs = _manager.ModelView.DialogsModel.Dialogs;
            while (!dialogs.IsShown)
            {
                yield return new global::UnityEngine.WaitForEndOfFrame();
            }

            while (dialogs.IsShown)
            {
                yield return new global::UnityEngine.WaitForEndOfFrame();
            }

            global::Assets.Core.Models.InventoryModels.Inventory.IInventory equip = _player.Character.Equip.InventoryParts[0];
            bool hasWeapon = !equip.Cells[0].IsEmpty();
            bool hasBoots = !equip.Cells[4].IsEmpty();
            int speechIndex = (hasWeapon ? 2 : 0) | (hasBoots ? 1 : 0);
            _controller.BattleUiController.Speech(
                _characterController.CachedTransform,
                global::Assets.Core.Any.NotifyHud.NotifyHudType.Neutral,
                global::Assets.Core.Any.NotifyHud.NotifyHudPriority.Great,
                _speechItems[speechIndex],
                _duration);
            _coroutine = null;
        }

        // PORTED_RVA: 0x4bd7174
        protected override void OnDisposed()
        {
            if (_coroutine != null)
            {
                _manager.StopCoroutine(_coroutine);
            }

            _coroutine = null;
        }
    }
}
