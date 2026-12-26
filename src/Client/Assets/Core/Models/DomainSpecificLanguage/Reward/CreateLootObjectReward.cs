// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CreateLootObjectReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public sealed class CreateLootObjectReward : CreateLocationObjectReward
    {
        private readonly string _lootObject;
        private readonly bool _alsoCreateAsLocationObject;

        // PORTED_RVA: 0x46e18c8
        public CreateLootObjectReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _lootObject = descrNode.GetString("loot_object", "");
            _alsoCreateAsLocationObject = descrNode.GetBool("also_create_as_location_object", true);
        }

        // PORTED_RVA: 0x46e1990
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = (LocationModel)entity;
            LootObjectDescription description = location.Context.References.LootObjects[_lootObject];
            string pointOfInterestId = RelativeToPointOfInterestId.GetLabel(location, arguments);
            Vector3 position = GetLocationObjectPosition(location, arguments, pointOfInterestId);
            float rotation = location.AdjustRotationRelativeToPointOfInterest(SetNode.GetVector3("rotation").y, pointOfInterestId);
            string uId = location.LocationObjects.GetNewUniqueIndex();
            LootObjectModel lootObject = new LootObjectModel(uId, location.Context, description, SetNode, position, new Vector3(0f, rotation, 0f));
            lootObject.Init(location);
            location.LootObjects.AddItem(lootObject, lootObject.UId, SetNode);
            if (_alsoCreateAsLocationObject)
            {
                location.LocationObjects.AddItem(lootObject, lootObject.UId, SetNode);
            }
            return new EmptyRewardResult(Type);
        }
    }
}
