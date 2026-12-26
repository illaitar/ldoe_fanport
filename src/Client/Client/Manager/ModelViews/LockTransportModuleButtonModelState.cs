// PORTED_CLASS: Client.Manager.ModelViews.LockTransportModuleButtonModelState
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Client.Manager.ModelViews
{
    public class LockTransportModuleButtonModelState : BaseTransportModuleButtonModelState
    {
        // PORTED_RVA: 0x4ea86e8
        public ILabel MessageTerm { get; }

        // PORTED_RVA: 0x4ea86f0
        public float MessageTime { get; }

        // PORTED_RVA: 0x4ea86f8
        public string StackId { get; }

        // PORTED_RVA: 0x4ea8700
        public int StateIndex { get; }

        // PORTED_RVA: 0x4ea758c
        public LockTransportModuleButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            MessageTerm = FactoryManager.Factory.Build<ILabel>(descrNode.GetValue("message_term"));
            MessageTime = descrNode.GetFloat("message_time");
            StackId = descrNode.GetString("stack_id", "");
            StateIndex = descrNode.GetInt("state_index", 1);
        }

        // PORTED_RVA: 0x4ea792c
        public override bool Check(BattleContext context, CharacterModel character)
        {
            if (!base.Check(context, character))
            {
                return false;
            }

            return character.Transport.ModuleBox.ContainsId(StackId);
        }
    }
}
