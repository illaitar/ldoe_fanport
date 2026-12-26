// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Labels.StringFromBehaviourBlackboardLabel
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Labels
{
    public class StringFromBehaviourBlackboardLabel : ILabel
    {
        private readonly string _blackboardVariableId;

        // PORTED_RVA: 0x46733dc
        public StringFromBehaviourBlackboardLabel(IDictionary<string, object> descrNode)
        {
            _blackboardVariableId = descrNode.GetString("blackboard_variable_id");
        }

        // PORTED_RVA: 0x4673468
        public string GetLabel(IEntity entity, IArguments arguments = default)
        {
            if (!(entity is CharacterModel characterModel))
            {
                return string.Empty;
            }

            return characterModel.Blackboard.GetValue<string>(_blackboardVariableId);
        }
    }
}
