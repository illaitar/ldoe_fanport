// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.FishingRodChecker
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class FishingRodChecker : LocationObjectCheckerBase
    {
        private readonly HashSet<string> _whitelist;

        // PORTED_RVA: 0x605948c
        public FishingRodChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _whitelist = descrNode.GetHashSetString("whitelist");
        }

        // PORTED_RVA: 0x6059508
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            CharacterModel character = (CharacterModel)owner;
            return CheckRods(character.Inventories) || CheckRods(character.Equip);
        }

        // PORTED_RVA: 0x6059594
        private bool CheckRods(IInventories inventories)
        {
            List<IInventoryStack> rods = inventories.GetStacksByTag<IInventoryStack>("fishing_rod").ToList();
            if (_whitelist.Count == 0 && rods.Count > 0)
            {
                return true;
            }
            foreach (IInventoryStack rod in rods)
            {
                if (_whitelist.Contains(rod.Id))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
