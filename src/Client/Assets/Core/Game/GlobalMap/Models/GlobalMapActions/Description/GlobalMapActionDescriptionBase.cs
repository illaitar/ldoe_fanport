// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description.GlobalMapActionDescriptionBase
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description
{
    public abstract class GlobalMapActionDescriptionBase : global::Assets.Core.Models.Description.TypedDescription, global::Assets.Core.Game.GlobalMap.Models.GlobalMapActions.Description.IGlobalMapActionDescription, global::Assets.Core.Models.Description.ITypedDescription, global::Assets.Core.Models.Description.IDescription, global::Assets.Core.Models.Identified.IIdentified, global::Core.Models.Typed.ITyped
    {
        private readonly global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement _requirement;
        private readonly global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward _reward;

        // PORTED_RVA: 0x484e660
        public string ActionType { get; }

        // PORTED_RVA: 0x484e668
        public float DelaySeconds { get; }

        // PORTED_RVA: 0x484dfdc
        protected GlobalMapActionDescriptionBase(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _requirement = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement>(descrNode.TryGetNode("requirement"));
            _reward = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(descrNode.TryGetNode("reward"));
            global::System.Collections.Generic.IDictionary<string, object> settingsNode = descrNode.TryGetNode("settings");
            ActionType = settingsNode.GetString("type", "");
            DelaySeconds = settingsNode.GetFloat("delay", 0f);
        }

        // PORTED_RVA: 0x484e670
        public virtual bool Check(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments)
        {
            return _requirement.Check(entity, arguments);
        }

        // PORTED_RVA: 0x484e728
        public void Make(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments)
        {
            if (Check(entity, arguments))
            {
                _reward.Award(entity, arguments);
                OnMake(entity, arguments);
            }
        }

        protected abstract void OnMake(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments);
    }
}
