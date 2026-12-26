// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.InsertLocationObjectsComponentDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class InsertLocationObjectsComponentDescription : LocationObjectTriggerComponentDescription
    {
        private readonly string _rewardId;
        private readonly string _requirementId;
        private readonly string _objectId;
        private readonly bool _isLootObject;

        // PORTED_RVA: 0x5fb02e0
        public InsertLocationObjectsComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _rewardId = descrNode.GetString("reward_id", string.Empty);
            _requirementId = descrNode.GetString("requirement_id", string.Empty);
            _objectId = descrNode.GetString("object_id", string.Empty);
            _isLootObject = descrNode.GetBool("is_loot_object", false);
        }

        // PORTED_RVA: 0x5fb0428
        public bool TryPlaceLocationObject(BattleContext context, Vector3 position, Vector3 rotation)
        {
            LocationModel locationModel = context.LocationModel;
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddEntity("location", locationModel);
            if (!context.References.Requirements[_requirementId].Requirement.Check(context.Player, arguments))
            {
                return false;
            }
            LocationObjectModel locationObjectModel = GetLocationObjectModel(context);
            locationObjectModel.Init(locationModel);
            locationObjectModel.Place(position, rotation);
            locationModel.LocationObjects.AddItem(locationObjectModel, locationObjectModel.UId);
            context.References.Rewards[_rewardId].Reward.Award(context.Player, arguments);
            return true;
        }

        // PORTED_RVA: 0x5fb07d8
        private LocationObjectModel GetLocationObjectModel(BattleContext context)
        {
            LocationModel locationModel = context.LocationModel;
            if (!_isLootObject)
            {
                LocationObjectDescription description = context.References.LocationObjectDescriptions[_objectId];
                return FactoryManager.Factory.Build<LocationObjectModel>(
                    description.Type,
                    locationModel.LocationObjects.GetNewUniqueIndex(),
                    locationModel.Context,
                    description,
                    EmptyRaw.Default);
            }
            LootObjectDescription lootDescription = context.References.LootObjects[_objectId];
            return FactoryManager.Factory.Build<LocationObjectModel>(
                "loot",
                locationModel.LocationObjects.GetNewUniqueIndex(),
                locationModel.Context,
                lootDescription,
                EmptyRaw.Default);
        }
    }
}
