// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.HaveReadyRewardsRequirement
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Seasons;
using Assets.Core.Models.Shop.ShopAbonement;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class HaveReadyRewardsRequirement : Requirement
    {
        private readonly ILabel _seasonId;
        private readonly Circuit _circuit;

        // PORTED_RVA: 0x4763128
        public HaveReadyRewardsRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _seasonId = FactoryManager.Factory.Build<ILabel>(descrNode.GetValue("season_id", ""));
            string circuitStr = descrNode.GetValue<object>("circuit").ToString();
            _circuit = circuitStr switch
            {
                "battle_pass_circuit" => Circuit.BattlePass,
                "battle_pass_plus_circuit" => Circuit.BattlePassPlus,
                _ => throw new ArgumentOutOfRangeException("circuitStr", descrNode, "Invalid circuit value in have_ready_rewards requirement. Must be 'battle_pass_circuit' or 'battle_pass_plus_circuit'.")
            };
        }

        // PORTED_RVA: 0x47633bc
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            SeasonDescription season = entity.Context.References.Seasons[_seasonId.GetLabel(entity, arguments)];
            ShopQuestsBoxDescription abonement = entity.Context.References.ShopAbonementsDescriptions.Get<ShopQuestsBoxDescription>(season.ShopAbonementId);
            return abonement.HaveReadyRewards(entity.Context.Player, _circuit) && abonement.GetRewardsCount(GameManager.Instance, _circuit) > 0;
        }
    }
}
