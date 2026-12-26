// PORTED_CLASS: Assets.Core.Models.Avatar.View.ExtensionControllerDescription
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Description;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.LocationObjectChecker;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Avatar.View
{
    public class ExtensionControllerDescription : TypedDescription
    {
        private readonly List<string> _checkersId;

        // PORTED_RVA: 0x5f3fbfc
        public ExtensionControllerDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _checkersId = descrNode.GetStringList("checkers");
        }

        // PORTED_RVA: 0x5f40c70
        public bool Check(BattleContext context, CharacterModel model)
        {
            Descriptions<ILocationObjectChecker> checkers = context.References.LocationObjectCheckers;
            for (int i = 0; i < _checkersId.Count; i++)
            {
                if (!checkers[_checkersId[i]].Check(context, model, model, EmptyReasoner.Default))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
