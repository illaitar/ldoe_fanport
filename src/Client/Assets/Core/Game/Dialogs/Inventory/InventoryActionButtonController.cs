// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryActionButtonController
namespace Assets.Core.Game.Dialogs.Inventory
{
    public class InventoryActionButtonController : global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.UiPushButtonController
    {
        [global::UnityEngine.SerializeField]
        private string _keyId;
        [global::UnityEngine.SerializeField]
        private string _inputActionId;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryActionButtonContainer _buttonContainer;
        private bool _isActive;
        private global::System.Action _onclick;

        public bool Interactable
        {
            // PORTED_RVA: 0x50479c8
            get => _buttonContainer != null && _buttonContainer.Button != null && _buttonContainer.Button.interactable;
        }

        public override string KeyId
        {
            // PORTED_RVA: 0x5047a88
            get => _keyId;
        }

        public override string InputActionId
        {
            // PORTED_RVA: 0x5047a90
            get => _inputActionId;
        }

        // PORTED_RVA: 0x5047a98
        protected override void OnInit()
        {
            _buttonContainer = Container as global::Assets.Core.Game.Dialogs.Inventory.InventoryActionButtonContainer;
        }

        // PORTED_RVA: 0x5047b54
        protected override void StateDeactivated()
        {
            if (InitedController && _isActive && Interactable)
            {
                _onclick?.Invoke();
            }
        }

        // PORTED_RVA: 0x5047b9c
        protected override void OnDispose()
        {
            _onclick = null;
        }

        // PORTED_RVA: 0x5047ba8
        public void SetOnClick(global::System.Action action)
        {
            _onclick = action;
        }

        // PORTED_RVA: 0x5047bb0
        public void ChangeInteractable(bool isInteractable)
        {
            if (_buttonContainer != null && _buttonContainer.Button != null)
            {
                _buttonContainer.Button.interactable = isInteractable;
            }
        }

        // PORTED_RVA: 0x5047c80
        public void SetLocalizationTerm(string term)
        {
            if (_buttonContainer != null && _buttonContainer.ButtonLocalize != null)
            {
                _buttonContainer.ButtonLocalize.SetTerm(term);
            }
        }

        // PORTED_RVA: 0x5047d50
        public void SetActive(bool isActive)
        {
            _isActive = isActive;
            Container.Root.SetActive(isActive);
        }

        // PORTED_RVA: 0x5047d7c
        public InventoryActionButtonController()
        {
            _isActive = true;
        }
    }
}
