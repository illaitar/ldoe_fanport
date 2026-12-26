// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.BikeSpeedLimitChecker
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class BikeSpeedLimitChecker : LocationObjectCheckerBase
    {
        private readonly float _limit;

        // PORTED_RVA: 0x60501ac
        public BikeSpeedLimitChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _limit = descrNode.GetFloat("limit", 0f);
        }

        // PORTED_RVA: 0x6050224
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (owner == null)
            {
                AnalyticsManager.TrackClientError("error_id_47_reason_owner_null", string.Empty);
            }
            if (((CharacterModel)owner).Transport == null)
            {
                AnalyticsManager.TrackClientError("error_id_47_reason_transport_null", string.Empty);
            }
            return ((CharacterModel)owner).Transport.DriveMagnitude < _limit;
        }
    }
}
