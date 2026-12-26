// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.ContainTaggedStackChecker
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class ContainTaggedStackChecker : LocationObjectCheckerBase
    {
        private readonly List<string> _tags;

        // PORTED_RVA: 0x6056a00
        public ContainTaggedStackChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _tags = descrNode.GetStringList("tags");
        }

        // PORTED_RVA: 0x6056a7c
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            CharacterModel character = (CharacterModel)owner;
            foreach (string tag in _tags)
            {
                if (character.Inventories.GetStacksByTag<IInventoryStack>(tag).ToList().Count > 0 ||
                    character.Equip.GetStacksByTag<IInventoryStack>(tag).ToList().Count > 0)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
