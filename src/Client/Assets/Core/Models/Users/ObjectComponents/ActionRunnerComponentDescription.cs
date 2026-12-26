// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.ActionRunnerComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class ActionRunnerComponentDescription : ObjectComponentDescription
    {
        // PORTED_RVA: 0x5fadc0c
        public List<string> ActionIds { get; }

        // PORTED_RVA: 0x5fadc14
        public string RegisterKey { get; }

        // PORTED_RVA: 0x5fadc1c
        public ActionRunnerComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ActionIds = descrNode.GetStringList("actions");
            RegisterKey = descrNode.GetString("register_key", id);
        }

        // PORTED_RVA: 0x5fadcf8
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fadcfc
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
