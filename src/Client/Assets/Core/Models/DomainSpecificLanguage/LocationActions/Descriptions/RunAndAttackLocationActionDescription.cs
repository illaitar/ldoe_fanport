// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.RunAndAttackLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class RunAndAttackLocationActionDescription : AttackInMovementLocationActionDescription
    {
        public List<AttackWhileRunningDescription> AttacksWhileRunning
        {
            // PORTED_RVA: 0x45e2550
            get;
        }

        // PORTED_RVA: 0x45e2558
        public RunAndAttackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            AttacksWhileRunning = new List<AttackWhileRunningDescription>();
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("attacks_while_running"))
            {
                AttacksWhileRunning.Add(new AttackWhileRunningDescription(node));
            }
            AttacksWhileRunning.Sort((current, other) => current.TimeProgressValueForStart.CompareTo(other.TimeProgressValueForStart));
        }
    }
}
