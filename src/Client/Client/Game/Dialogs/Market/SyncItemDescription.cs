// PORTED_CLASS: Client.Game.Dialogs.Market.SyncItemDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Client.Models.References;
using Extensions;
using Models.SyncActions;

namespace Client.Game.Dialogs.Market
{
    public sealed class SyncItemDescription : ItemDescription
    {
        private IReward _buyReward;

        // PORTED_RVA: 0x5129efc
        public string PriceActionId { get; }

        // PORTED_RVA: 0x5129f04
        public override IReward BuyReward => _buyReward ??= ResolveBuyReward();

        // PORTED_RVA: 0x512a22c
        public SyncItemDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            PriceActionId = descrNode.GetString("price_action_id", string.Empty);
        }

        // PORTED_RVA: 0x512a2b8
        public bool TryGetPriceAction(GameManager manager, out ISyncPriceAction priceAction)
        {
            if (!manager.References.SyncActions.TryGetValue(PriceActionId, out priceAction))
            {
                return false;
            }

            return References.Instance.SyncReferences.Get<ISyncAction>("actions").TryGetValue(priceAction.ServerAction, out _);
        }

        // PORTED_RVA: 0x512a520
        public override double GetPrice(GameManager manager)
        {
            if (!TryGetPriceAction(manager, out ISyncPriceAction priceAction))
            {
                return 0.0;
            }

            return priceAction.SyncPrice.GetAmount(manager.Player);
        }

        // PORTED_RVA: 0x5129f44
        private IReward ResolveBuyReward()
        {
            if (GameManager.Instance.References.SyncActions.TryGetValue(PriceActionId, out ISyncPriceAction action) &&
                action.Reward != null)
            {
                return action.Reward;
            }

            return FactoryManager.Factory.Build<IReward>(
                "empty",
                new Dictionary<string, object> { { "type", "empty" } });
        }
    }
}
