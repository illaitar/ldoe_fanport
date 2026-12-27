// PORTED_CLASS: Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.AdaptiveOfferGroupParameterDescription
namespace Assets.Core.Manager.InitAnalyticsEventParameterDescriptions
{
    public sealed class AdaptiveOfferGroupParameterDescription : global::Assets.Core.Models.Description.TypedDescription, global::Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.IInitAnalyticsEventParameterDescription, global::Assets.Core.Models.Description.ITypedDescription, global::Assets.Core.Models.Description.IDescription, global::Assets.Core.Models.Identified.IIdentified, global::Core.Models.Typed.ITyped
    {
        // PORTED_RVA: 0x58c0e50
        public AdaptiveOfferGroupParameterDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x58c0e58
        public global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<string, object>> GetAsync(global::Assets.Core.Manager.GameManager manager)
        {
            if (manager?.Player?.ShopModel == null)
            {
                return global::Framework.Legacy.Core.Awaiter.CompletedAwaiter.Of(new global::System.ValueTuple<string, object>(Id, string.Empty));
            }
            using (global::UnityEngine.Pool.CollectionPool<global::System.Collections.Generic.List<global::Assets.Core.Models.Shop.Model.IShopPackModel>, global::Assets.Core.Models.Shop.Model.IShopPackModel>.Get(out global::System.Collections.Generic.List<global::Assets.Core.Models.Shop.Model.IShopPackModel> packs))
            using (global::UnityEngine.Pool.CollectionPool<global::System.Collections.Generic.List<string>, string>.Get(out global::System.Collections.Generic.List<string> pairIds))
            {
                manager.Player.ShopModel.GetActivePacksWithTag("adaptive", packs);
                foreach (global::Assets.Core.Models.Shop.Model.IShopPackModel pack in packs)
                {
                    if (global::Assets.Core.Game.Shop.Payment.AdaptiveOffersAnalytics.TryGetPairId(pack, out string pairId))
                    {
                        pairIds.Add(pairId);
                    }
                }

                pairIds.Sort(string.CompareOrdinal);
                return global::Framework.Legacy.Core.Awaiter.CompletedAwaiter.Of(new global::System.ValueTuple<string, object>(Id, string.Join(",", pairIds)));
            }
        }
    }
}
