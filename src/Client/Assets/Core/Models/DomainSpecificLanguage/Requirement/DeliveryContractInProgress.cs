// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.DeliveryContractInProgress
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class DeliveryContractInProgress : Requirement
    {
        private readonly string _deliveryStorageId;
        private readonly string _contract;

        // PORTED_RVA: 0x47581f8
        public string DeliveryStorageId => _deliveryStorageId;

        // PORTED_RVA: 0x4758200
        public DeliveryContractInProgress(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _deliveryStorageId = descrNode.GetString("delivery_storage_id", "");
            _contract = descrNode.GetString("contract", "");
        }

        // PORTED_RVA: 0x47582ec
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            PlayerStorageModel storage = entity.Context.Player.PlayerStorages.GetModel(_deliveryStorageId);
            if (storage.PropertiesNode.TryGetValue("current_contract", out object currentContract) && (string)currentContract == _contract)
            {
                return storage.PropertiesNode.GetInt("state", 0) == 2;
            }
            return false;
        }
    }
}
