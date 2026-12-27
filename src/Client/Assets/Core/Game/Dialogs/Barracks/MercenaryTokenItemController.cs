// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.MercenaryTokenItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Dialogs.Barracks
{
    public class MercenaryTokenItemController : global::Assets.Core.Game.ControllerBase, global::UnityEngine.EventSystems.IPointerUpHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerDownHandler
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _rootGo;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image _icon;
        [global::UnityEngine.SerializeField]
        protected global::TMPro.CustomText _amount;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Button _button;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateGameObject _stateGroup;
        protected global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Models.Model.Mercenaries.Token.MercenaryTokenDescription> _selection;
        private global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryTokenDescription _tokenDescription;
        public global::Models.Model.Mercenaries.Token.MercenaryTokenDescription SyncTokenDescription { get; private set; }

        // PORTED_RVA: 0x52bf02c
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Models.Model.Mercenaries.Token.MercenaryTokenDescription syncTokenDescription, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Models.Model.Mercenaries.Token.MercenaryTokenDescription> selection)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _manager = manager;
            SyncTokenDescription = syncTokenDescription;
            _selection = selection;
            if (!_manager.References.NewMercenariesDescription.Tokens.TryGetValue(syncTokenDescription.Id, out _tokenDescription))
            {
                throw new global::System.Exception("There is no token description. Id " + syncTokenDescription.Id);
            }
            _icon.sprite = _manager.LoadManager.GetSprite(_tokenDescription.Icon);
            UpdateAmount();
            UpdateSelectedState(null);
            _manager.Player.NewMercenaries.TokensUpdated += OnTokenUpdated;
            _selection.Selected += OnSelected;
            _button.onClick.AddListener(OnClickHandler);
        }

        // PORTED_RVA: 0x52bf350
        public void SetVisible(bool value)
        {
            _rootGo.SetSafeActive(value);
        }

        // PORTED_RVA: 0x52bf35c
        public void UpdateSelected()
        {
            _stateGroup.State = SyncTokenDescription == _selection.Item ? 1 : 0;
        }

        // PORTED_RVA: 0x52bf3a8
        private void OnTokenUpdated()
        {
            UpdateAmount();
        }

        // PORTED_RVA: 0x52bf3b4
        protected virtual void UpdateAmount()
        {
            var token = _manager.Player.NewMercenaries.GetMercenaryToken(SyncTokenDescription.Id);
            int amount = token.IsRight ? (int)token.AsRight.Amount : 0;
            _amount.text = amount.ToString();
        }

        // PORTED_RVA: 0x52bf59c
        private void OnSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Models.Model.Mercenaries.Token.MercenaryTokenDescription> self, global::Models.Model.Mercenaries.Token.MercenaryTokenDescription olditem, global::Models.Model.Mercenaries.Token.MercenaryTokenDescription newitem)
        {
            UpdateSelectedState(newitem);
        }

        // PORTED_RVA: 0x52bf324
        private void UpdateSelectedState(global::Models.Model.Mercenaries.Token.MercenaryTokenDescription newitem)
        {
            _stateGroup.State = SyncTokenDescription == newitem ? 1 : 0;
        }

        // PORTED_RVA: 0x52bf5a4
        private void OnClickHandler()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            if (_selection.Item == SyncTokenDescription)
            {
                return;
            }
            _selection.Item = SyncTokenDescription;
        }

        // PORTED_RVA: 0x52bf64c
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            _manager.Player.NewMercenaries.TokensUpdated -= OnTokenUpdated;
            _selection.Selected -= OnSelected;
            _button.onClick.RemoveListener(OnClickHandler);
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x52bf808
        public void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x52bf834
        public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (_tokenDescription == null)
            {
                return;
            }
            var rectTransform = (global::UnityEngine.RectTransform)transform;
            _manager.ModelView.TooltipModelView.ShowTooltip(_tokenDescription.Name, _tokenDescription.Description, transform.position, global::UnityEngine.Vector3.up * (rectTransform.rect.height * 0.8f));
        }

        public MercenaryTokenItemController() { }
    }
}
