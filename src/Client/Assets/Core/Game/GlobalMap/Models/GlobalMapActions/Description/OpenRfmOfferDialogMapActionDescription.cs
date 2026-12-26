// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description.OpenRfmOfferDialogMapActionDescription
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description
{
    public class OpenRfmOfferDialogMapActionDescription : global::Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description.GlobalMapActionDescriptionBase
    {
        private readonly string _dialogId;

        // PORTED_RVA: 0x484f140
        public OpenRfmOfferDialogMapActionDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _dialogId = descrNode.GetString("dialog_id", "");
        }

        // PORTED_RVA: 0x484f1dc
        protected override void OnMake(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments)
        {
            global::System.ValueTuple<string, bool, double>? firstActiveOffer = entity.Context.Player.RfmOffer.FirstActiveOffer;
            if (!firstActiveOffer.HasValue)
            {
                return;
            }
            if (!entity.Context.References.RfmOffers.Offers.TryGetValue(firstActiveOffer.Value.Item1, out global::Assets.Core.Models.Rfm.RfmOfferDescription offerDescription))
            {
                return;
            }
            global::Assets.Core.Game.Shop.Views.Packs.ShopPackViewDescriptionBase packDescription = offerDescription.GetPackDescription<global::Assets.Core.Game.Shop.Views.Packs.ShopPackViewDescriptionBase>();
            if (packDescription == null)
            {
                return;
            }
            global::System.Collections.Generic.Dictionary<string, object> parameters = new global::System.Collections.Generic.Dictionary<string, object>
            {
                { "is_rfm", true },
                { "pack", packDescription },
                { "rfm_offer_id", offerDescription.Id },
            };
            entity.Context.ModelView.DialogsModel.ShowOverlayDialogDeferred(
                new global::Assets.Core.Manager.ModelViews.DialogParams(_dialogId, parameters),
                null);
        }
    }
}
