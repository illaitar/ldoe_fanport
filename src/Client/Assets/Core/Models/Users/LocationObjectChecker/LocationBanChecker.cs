// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.LocationBanChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class LocationBanChecker : LocationObjectCheckerBase
    {
        private readonly List<string> _locationIds;
        private readonly bool _useOnlyOnLocationList;

        // PORTED_RVA: 0x605c21c
        public LocationBanChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _locationIds = descrNode.GetStringList("location_ids");
            _useOnlyOnLocationList = descrNode.GetBool("use_only_on_location_list", false);
        }

        // PORTED_RVA: 0x605c2d4
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (_useOnlyOnLocationList)
            {
                return _locationIds.Contains(context.LocationModel.Description.Id);
            }
            return !_locationIds.Contains(context.LocationModel.Description.Id);
        }
    }
}
