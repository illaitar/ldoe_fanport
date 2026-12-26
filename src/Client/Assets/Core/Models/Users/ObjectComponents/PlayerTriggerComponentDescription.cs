// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.PlayerTriggerComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class PlayerTriggerComponentDescription : ObjectComponentDescription, ITriggerComponentDescription, IObjectComponentDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly string _triggerId;

        // PORTED_RVA: 0x5fb5cf4
        public PlayerTriggerComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _triggerId = descrNode.GetString("trigger_id", string.Empty);
        }

        // PORTED_RVA: 0x5fb5dac
        public void SetTrigger(LocationModel location, LocationObjectModel objectModel, bool value)
        {
            location.Context.Player.BoolFlags[_triggerId].SetActive(value);
        }

        // PORTED_RVA: 0x5fb5e38
        public bool CheckTrigger(LocationModel location, LocationObjectModel objectModel)
        {
            return location.Context.Player.BoolFlags[_triggerId].IsActive;
        }

        // PORTED_RVA: 0x5fb5eb4
        public string GetTriggerId(LocationModel location, LocationObjectModel objectModel)
        {
            return _triggerId;
        }

        // PORTED_RVA: 0x5fb5ebc
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fb5ec0
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
