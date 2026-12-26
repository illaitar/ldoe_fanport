// PORTED_CLASS: Assets.Core.Manager.LocalCommands.ActionLocalCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;
using Assets.Core.Manager.Ads;
using Assets.Core.Manager.ModelViews.Ads;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.Entity;

namespace Assets.Core.Manager.LocalCommands
{
    public class ActionLocalCommand : LocalCommand
    {
        private readonly string _actionId;

        // PORTED_RVA: 0x585a628
        public override string Type => "action_command";

        // PORTED_RVA: 0x585a668
        public ActionLocalCommand(GameManager manager, IDictionary<string, object> initNode) : base(manager, initNode)
        {
            _actionId = initNode.GetString("action_id", "");
        }

        // PORTED_RVA: 0x585a7a8
        public ActionLocalCommand(IEntity entity, string actionDescriptionId) : base(entity)
        {
            _actionId = actionDescriptionId;
        }

        // PORTED_RVA: 0x585a910
        public override void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            if (Entity.Context.References.Actions.TryGetValue(_actionId, out IActionDescription value))
            {
                if (value.Price is ShowAdsPrice adsPrice)
                {
                    IncrementAdsResource(adsPrice);
                }
                var (entity, arguments) = GetParamsForActionReward();
                _ = value.Reward.AwardAsync(entity, arguments);
                OnExecute();
            }
        }

        // PORTED_RVA: 0x585ace4
        protected virtual bool CanExecute()
        {
            return true;
        }

        // PORTED_RVA: 0x585abf4
        private void IncrementAdsResource(ShowAdsPrice adsPrice)
        {
            _ = new RewardedAdsContext(Entity.Context, adsPrice.AdUnitId).ResolveWatchedAds(AdsShowResult.Completed);
        }

        // PORTED_RVA: 0x585acec
        protected virtual (IEntity, IArguments) GetParamsForActionReward()
        {
            return (Entity, null);
        }

        // PORTED_RVA: 0x585ad50
        protected override void OnSerialize(ISerializeWriter writer)
        {
            writer.NextValue();
            writer.WriteKeyValue("action_id", _actionId);
        }
    }
}
