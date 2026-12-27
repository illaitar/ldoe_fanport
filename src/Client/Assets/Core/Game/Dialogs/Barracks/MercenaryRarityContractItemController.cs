// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.MercenaryRarityContractItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Barracks
{
    public sealed class MercenaryRarityContractItemController : global::Assets.Core.Game.Dialogs.Barracks.MercenaryContractItemController, global::UnityEngine.EventSystems.IPointerUpHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerDownHandler
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateElementBase _rarityState;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateElementBase _zeroAmountState;

        // PORTED_RVA: 0x52beb80
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Models.Model.Mercenaries.MercenaryContract.MercenaryContractDescription syncContractDescription, global::Models.Model.Mercenaries.Mercenary.IMercenary currentMercenary)
        {
            base.Init(manager, syncContractDescription, currentMercenary);
            _rarityState.State = _manager.References.NewMercenariesDescription.Mercenaries[_syncContractDescription.Id].Rarity;
        }

        // PORTED_RVA: 0x52bec40
        protected override void UpdateAmount()
        {
            var contract = _manager.Player.NewMercenaries.GetMercenaryContractById(_syncContractDescription.Id);
            long amount = contract.IsRight ? contract.AsRight.Amount : 0L;
            _amount.text = amount.ToString();
            _zeroAmountState.State = amount > 0 ? 1 : 0;
        }

        // PORTED_RVA: 0x52bee4c
        public void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x52bee78
        public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (_syncContractDescription == null)
            {
                return;
            }
            var rectTransform = (global::UnityEngine.RectTransform)transform;
            _manager.ModelView.TooltipModelView.ShowTooltip(_contractDescription.Name, _contractDescription.Description, transform.position, global::UnityEngine.Vector3.up * (rectTransform.rect.height * 0.8f));
        }

        // PORTED_RVA: 0x52befe8
        protected override void OnDispose()
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        public MercenaryRarityContractItemController() { }
    }
}
