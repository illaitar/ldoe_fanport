// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.CutsceneLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public sealed class CutsceneLocationActionDescription : LocationActionDescriptionBase
    {
        public string ControllableActivationTrigger
        {
            // PORTED_RVA: 0x45daca4
            get;
        }

        public string ListenableCompletionTrigger
        {
            // PORTED_RVA: 0x45dacac
            get;
        }

        public float RevertDelay
        {
            // PORTED_RVA: 0x45dacb4
            get;
        }

        // PORTED_RVA: 0x45dacbc
        public CutsceneLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ControllableActivationTrigger = descrNode.GetString("controllable_activation_trigger", string.Empty);
            ListenableCompletionTrigger = descrNode.GetString("listenable_completion_trigger", string.Empty);
            RevertDelay = descrNode.GetFloat("revert_delay", 3f);
        }
    }
}
