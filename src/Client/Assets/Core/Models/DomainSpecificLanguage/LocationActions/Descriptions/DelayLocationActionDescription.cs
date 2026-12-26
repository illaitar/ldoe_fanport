// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.DelayLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class DelayLocationActionDescription : LocationActionDescriptionBase
    {
        public float Delay
        {
            // PORTED_RVA: 0x45db818
            get;
        }

        public float Duration
        {
            // PORTED_RVA: 0x45db820
            get;
        }

        public bool StopMove
        {
            // PORTED_RVA: 0x45db828
            get;
        }

        public bool Interrupted
        {
            // PORTED_RVA: 0x45db830
            get;
        }

        public bool IsSimple
        {
            // PORTED_RVA: 0x45db838
            get;
            // PORTED_RVA: 0x45db840
            protected set;
        }

        // PORTED_RVA: 0x45d7e04
        public DelayLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Delay = descrNode.GetFloat("delay");
            Duration = descrNode.GetFloat("duration");
            StopMove = descrNode.GetBool("stop_move", true);
            Interrupted = descrNode.GetBool("interrupted");
            IsSimple = descrNode.GetBool("is_simple");
        }
    }
}
