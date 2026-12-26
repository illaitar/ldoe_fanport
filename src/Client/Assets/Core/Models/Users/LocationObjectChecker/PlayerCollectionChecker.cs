// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.PlayerCollectionChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class PlayerCollectionChecker : LocationObjectCheckerBase
    {
        private string _collectionId;

        // PORTED_RVA: 0x6063808
        public PlayerCollectionChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _collectionId = descrNode.GetString("collection_id", "");
        }

        // PORTED_RVA: 0x60638a4
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return !context.Player.Collections.Get<IBuildingCollection>(_collectionId).IsCompleted;
        }
    }
}
