// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ShopAbonementQuestsReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.ShopAbonement;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ShopAbonementQuestsReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly string _abonementId;

        // PORTED_RVA: 0x4729414
        public ShopAbonementQuestsReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _abonementId = descrNode.GetString("abonement_id", string.Empty);
        }

        // PORTED_RVA: 0x47294a4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IShopAbonementDescription abonement = References.Instance.ShopAbonementsDescriptions[_abonementId];
            Player player = (Player)entity;
            if (abonement.ActiveRequirement.Check(player))
            {
                abonement.QuestsReward.Award(player);
            }

            return new EmptyRewardResult(Type);
        }
    }
}
