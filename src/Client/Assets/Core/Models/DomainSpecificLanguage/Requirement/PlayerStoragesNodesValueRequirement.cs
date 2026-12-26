// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PlayerStoragesNodesValueRequirement
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PlayerStoragesNodesValueRequirement : Requirement
    {
        private readonly string _storageId;
        private readonly IList<string> _nodeIds;
        private readonly string _itemId;
        private readonly object _desiredValue;

        // PORTED_RVA: 0x4770994
        public string StorageId => _storageId;

        // PORTED_RVA: 0x477099c
        public PlayerStoragesNodesValueRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _storageId = descrNode.GetString("storage_id", "");
            _nodeIds = descrNode.GetStringList("node_ids");
            _itemId = descrNode.GetString("item_id", "");
            _desiredValue = descrNode.GetValue("desired_value", null);
        }

        // PORTED_RVA: 0x4770af8
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            PlayerStorageModels playerStorages = entity.Context.Player.PlayerStorages;
            if (!playerStorages.HasModel(_storageId))
            {
                return false;
            }
            PlayerStorageModel model = playerStorages.GetModel(_storageId);
            foreach (string nodeId in _nodeIds)
            {
                if (arguments != null && arguments.GetString("ignore_node", "").Equals(nodeId))
                {
                    continue;
                }
                if (!model.PropertiesNode.TryGetNode(nodeId).TryGetValue(_itemId, out object value))
                {
                    return false;
                }
                if (value.Equals(Convert.ChangeType(_desiredValue, value.GetType())))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
