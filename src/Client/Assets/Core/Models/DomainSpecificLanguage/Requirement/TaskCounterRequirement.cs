// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.TaskCounterRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class TaskCounterRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount _amount;

        // PORTED_RVA: 0x477af4c
        public string Quest { get; }

        // PORTED_RVA: 0x477af54
        public string Task { get; }

        // PORTED_RVA: 0x477af5c
        public TaskCounterRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _amount = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount>(
                global::Extensions.RawNodeExtension.GetValue(descrNode, "amount", (object)1));
            Quest = global::Extensions.RawNodeExtension.GetString(descrNode, "quest", string.Empty);
            Task = global::Extensions.RawNodeExtension.GetString(descrNode, "task", string.Empty);
        }

        // PORTED_RVA: 0x477b178
        private void PrintDebug()
        {
            if (!string.IsNullOrEmpty(Quest))
            {
                string.IsNullOrEmpty(Task);
            }
        }

        // PORTED_RVA: 0x477b1a8
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            global::Assets.Core.Models.QuestsNew.ICountableTask task = (global::Assets.Core.Models.QuestsNew.ICountableTask)entity.Context.Player.QuestsCollection.ActiveQuests[Quest].Tasks[Task];
            return task.TaskCounter >= _amount.Generate(entity, arguments);
        }
    }
}
