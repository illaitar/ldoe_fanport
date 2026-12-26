// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.PerkCompleteChecker
using System.Collections.Generic;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class PerkCompleteChecker : LocationObjectCheckerBase
    {
        private readonly string _perkId;

        // PORTED_RVA: 0x6062e30
        public PerkCompleteChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _perkId = descrNode.GetString("perk_id", "");
        }

        // PORTED_RVA: 0x6062ecc
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            PlayerPerk perk = context.Player.Perks[_perkId];
            return perk.CurrentGradeIndex >= perk.Description.Grades.Count - 1;
        }
    }
}
