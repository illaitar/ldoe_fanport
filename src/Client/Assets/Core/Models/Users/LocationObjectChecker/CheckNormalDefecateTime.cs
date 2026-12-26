// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.CheckNormalDefecateTime
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class CheckNormalDefecateTime : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x605597c
        public CheckNormalDefecateTime(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6055980
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            CharacterModel character = (CharacterModel)owner;
            ConsumableResource resource = character.Stats.Get<ConsumableResource>("defecate");
            IAmount amount = character.AvatarDescription.StatCriticals["defecate"];
            return resource.GetAmount() >= amount.Generate(context.Player, context.Player.Context.Arguments);
        }
    }
}
