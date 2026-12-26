// PORTED_CLASS: Client.Models.Behaviour.BehaviourExtensions
using System;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour;

namespace Client.Models.Behaviour
{
    public static class BehaviourExtensions
    {
        // PORTED_RVA: 0x4d79a2c
        public static ValueTuple<StateMachineBehaviour, bool> ExtractStateMachine(this IBehaviour characterBehaviour)
        {
            if (characterBehaviour is StateMachineBehaviour stateMachine)
            {
                return (stateMachine, true);
            }
            if (characterBehaviour is ExternalBehaviour external)
            {
                return external.Behaviour.ExtractStateMachine();
            }
            return (null, false);
        }

        // PORTED_RVA: 0x4d79b30
        public static string GetId(this IBehaviour characterBehaviour)
        {
            while (characterBehaviour != null)
            {
                if (characterBehaviour is StateMachineBehaviour stateMachine)
                {
                    return stateMachine.Description.Id;
                }
                if (characterBehaviour is ExternalBehaviour external)
                {
                    characterBehaviour = external.Behaviour;
                    continue;
                }
                if (characterBehaviour is Behaviour<IBehaviourDescription> behaviour)
                {
                    return behaviour.Description.Id;
                }
                return "undefined";
            }
            return "undefined";
        }

        // PORTED_RVA: 0x4d79d04
        public static string GetBlackboardDataId(this IBehaviour characterBehaviour)
        {
            while (characterBehaviour is ExternalBehaviour external)
            {
                characterBehaviour = external.Behaviour;
            }
            return characterBehaviour?.GetDescription()?.BlackboardDataId ?? string.Empty;
        }
    }
}
