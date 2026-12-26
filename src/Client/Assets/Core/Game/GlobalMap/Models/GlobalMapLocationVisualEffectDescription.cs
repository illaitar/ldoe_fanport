// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapLocationVisualEffectDescription
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models
{
    public class GlobalMapLocationVisualEffectDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x4844944
        public global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement Requirement { get; }

        // PORTED_RVA: 0x484494c
        public string PoolKeeperId { get; }

        // PORTED_RVA: 0x4844954
        public global::UnityEngine.Vector3 Position { get; }

        // PORTED_RVA: 0x4844960
        public global::UnityEngine.Vector3 Rotation { get; }

        // PORTED_RVA: 0x484496c
        public global::UnityEngine.Vector3 Scale { get; }

        // PORTED_RVA: 0x4844978
        public GlobalMapLocationVisualEffectDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Requirement = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement>(descrNode.TryGetNode("requirement"));
            PoolKeeperId = descrNode.GetString("pool_keeper_id", "");
            Position = descrNode.GetVector3("position", default);
            Rotation = descrNode.GetVector3("rotation", default);
            Scale = descrNode.GetVector3("scale", global::UnityEngine.Vector3.one);
        }
    }
}
