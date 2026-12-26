// PORTED_CLASS: Client.Manager.ModelViews.LockQuickUseButtonModelState
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Client.Manager.ModelViews
{
    public class LockQuickUseButtonModelState : ButtonModelState
    {
        // PORTED_RVA: 0x4ea7980
        public ILabel MessageTerm { get; }

        // PORTED_RVA: 0x4ea7988
        public float MessageTime { get; }

        // PORTED_RVA: 0x4ea7990
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x4ea7998
        public HashSet<string> Tags { get; }

        // PORTED_RVA: 0x4ea79a0
        public bool IsBlacklist { get; }

        // PORTED_RVA: 0x4ea79a8
        public string SlotTag { get; }

        // PORTED_RVA: 0x4ea79b0
        public LockQuickUseButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            MessageTerm = FactoryManager.Factory.Build<ILabel>(descrNode.GetValue("message_term"));
            MessageTime = descrNode.GetFloat("message_time");
            Requirement = FactoryManager.Factory.Build<IRequirement>(descrNode.TryGetNode("requirement"));
            Tags = descrNode.GetHashSetString("tags");
            IsBlacklist = descrNode.GetBool("is_blacklist");
            SlotTag = descrNode.GetString("slot_tag", "");
        }

        // PORTED_RVA: 0x4ea7ccc
        public override bool Check(BattleContext context, CharacterModel character)
        {
            TagInventoryCell cell = character.TaggedEquip[SlotTag];
            if (cell.IsEmpty())
            {
                return false;
            }

            if (cell.Stack.GetDescription().Tags.ContainsAny(Tags) == IsBlacklist)
            {
                return false;
            }

            return Requirement.Check(character, character.Context.Arguments);
        }
    }
}
