// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PlayerStoragesValueRequirement
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class PlayerStoragesValueRequirement : Requirement
    {
        private readonly string _storageId;
        private readonly string _itemId;
        private readonly object _desiredValue;

        // PORTED_RVA: 0x47710fc
        public string StorageId => _storageId;

        // PORTED_RVA: 0x4771104
        public PlayerStoragesValueRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _storageId = descrNode.GetString("storage_id", "");
            _itemId = descrNode.GetString("item_id", "");
            _desiredValue = descrNode.GetValue("desired_value", null);
        }

        // PORTED_RVA: 0x477122c
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            PlayerStorageModels playerStorages = entity.Context.Player.PlayerStorages;
            if (!playerStorages.HasModel(_storageId))
            {
                return false;
            }
            PlayerStorageModel model = playerStorages.GetModel(_storageId);
            if (model.PropertiesNode.TryGetValue(_itemId, out object value))
            {
                return value.Equals(Convert.ChangeType(_desiredValue, value.GetType()));
            }
            return false;
        }
    }
}
