// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.PerkGradeChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class PerkGradeChecker : LocationObjectCheckerBase
    {
        private readonly string _perkId;
        private readonly int _perkGrade;

        // PORTED_RVA: 0x605f0b8
        public PerkGradeChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _perkId = descrNode.GetString("perk_id", "");
            _perkGrade = descrNode.GetInt("perk_grade", 0);
        }

        // PORTED_RVA: 0x605f2c4
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return context.Player.Perks[_perkId].CurrentGradeIndex >= LockPerkGrade(context, owner, target);
        }

        // PORTED_RVA: 0x6062fbc
        protected virtual int LockPerkGrade(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return _perkGrade;
        }
    }
}
