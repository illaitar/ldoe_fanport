// PORTED_CLASS: Assets.Core.Models.LocationEventAction.WeightAvatar
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.LocationEventAction
{
    public class WeightAvatar
    {
        public IRequirement Requirement { get; }
        public float Weight { get; }
        public string Avatar { get; }
        public string Behaviour { get; }
        public string LocationObjectId { get; }

        // PORTED_RVA: 0x5ce7d70
        public WeightAvatar(IDictionary<string, object> descrNode)
        {
            Avatar = descrNode.GetString("avatar", "");
            Behaviour = descrNode.GetString("behaviour", "");
            Weight = descrNode.GetFloat("weight", 0f);
            LocationObjectId = descrNode.GetString("location_object_id", "");
            IDictionary<string, object> node = descrNode.TryGetNode("requirement");
            Requirement = FactoryManager.Factory.Build<IRequirement>(node.GetString("type", ""), new object[] { node });
        }
    }
}
