// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.PlayerCollectionComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class PlayerCollectionComponentDescription : ObjectComponentDescription
    {
        private readonly string _collectionId;

        // PORTED_RVA: 0x5fb5b10
        public PlayerCollectionComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _collectionId = descrNode.GetString("collection_id", string.Empty);
        }

        // PORTED_RVA: 0x5fb5bc8
        public IBuildingCollection GetCollection(Player player)
        {
            return player.Collections.Get<IBuildingCollection>(_collectionId);
        }

        // PORTED_RVA: 0x5fb5c24
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fb5c28
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
