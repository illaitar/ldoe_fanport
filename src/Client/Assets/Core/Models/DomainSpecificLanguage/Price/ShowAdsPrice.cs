// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.ShowAdsPrice
using System.Collections.Generic;
using Assets.Core.Manager.ModelViews.Ads;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.DomainSpecificLanguage.Price
{
    public class ShowAdsPrice : Price
    {
        private readonly string _adUnitId;

        // PORTED_RVA: 0x450d928
        public string AdUnitId => _adUnitId;

        // PORTED_RVA: 0x450d930
        public override bool IsAsync => true;

        // PORTED_RVA: 0x450d938
        public ShowAdsPrice(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _adUnitId = descrNode.GetString("ad_unit");
        }

        // PORTED_RVA: 0x450d9c4
        public override bool Check(IEntity entity, IArguments arguments = default, int count = 1)
        {
            return entity.Context.ModelView.AdsModelView.CheckAvailable(entity.Context, _adUnitId);
        }

        // PORTED_RVA: 0x450daec
        public override PaymentResult Pay(IEntity entity, IArguments arguments = default, int count = 1)
        {
            IAwaiter<bool> awaiter = ShowAds(entity, arguments);
            return new PaymentResult(awaiter.IsCompleted && awaiter.GetResult());
        }

        // PORTED_RVA: 0x450ddb8
        public override async IAwaiter<PaymentResult> PayAsync(IEntity entity, IArguments arguments = default)
        {
            return new PaymentResult(await ShowAds(entity, arguments));
        }

        // PORTED_RVA: 0x450dc1c
        private IAwaiter<bool> ShowAds(IEntity entity, IArguments arguments = default)
        {
            return entity.Context.ModelView.AdsModelView.ShowAds(new RewardedAdsContext(entity.Context, _adUnitId, null, null, arguments));
        }
    }
}
