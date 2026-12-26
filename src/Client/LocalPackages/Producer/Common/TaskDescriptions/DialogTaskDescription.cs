// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.DialogTaskDescription
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeDisplay("Show Dialog", "Показывает диалог через action локации и ждёт, пока его закроют", 0.8f, 0.5f, 0.3f, true, true, 1)]
    [NodeHint("{dialog_id} через {action_id}")]
    [NodeSearchAliases("dialog")]
    [ProducerType(typeof(IProducerTaskDescription), "dialog")]
    public class DialogTaskDescription : ProducerTaskDescription
    {
        // PORTED_RVA: 0x44e30f0
        [ContentDropdown("location_actions")]
        [FieldLabel(null)]
        public string ActionId { get; }

        // PORTED_RVA: 0x44e30f8
        [ContentDropdown("views/dialogs_view")]
        [FieldLabel(null)]
        public string DialogId { get; }

        // PORTED_RVA: 0x44e3100
        public DialogTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            ActionId = descrNode.GetString("action_id", string.Empty);
            DialogId = descrNode.GetString("dialog_id", string.Empty);
        }

        // PORTED_RVA: 0x44e31e8
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(ActionId) && !context.HasRootInputBinding("action_id"))
            {
                context.ErrorAt("dialog-action-id", "action_id", "Show Dialog нужен Action Id");
            }
        }
    }
}
