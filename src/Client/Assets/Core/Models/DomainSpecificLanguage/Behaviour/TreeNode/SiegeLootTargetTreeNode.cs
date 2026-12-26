// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SiegeLootTargetTreeNode
using Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget;
using Assets.Core.Models.Characters;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SiegeLootTargetTreeNode : SiegeTreeNode
    {
        // PORTED_RVA: 0x46a09ec
        protected override BuildingRaidTarget GetTargetBuilding(CharacterModel behaviourOwner)
        {
            return behaviourOwner.GetTarget<BuildingRaidTarget>(TargetType.SiegeLootTarget);
        }

        // PORTED_RVA: 0x46a0a40
        protected override void AfterActionComplete(bool isBroken)
        {
            if (!isBroken)
            {
                _action = null;
                return;
            }

            _behaviourOwner.ClearTarget(TargetType.SiegeLootTarget);
            _location.RaidObjects[TargetType.Loot].Add(_targetBuilding);
        }

        // PORTED_RVA: 0x46a0b40
        protected override void AfterC4Action()
        {
            _behaviourOwner.ClearTarget(TargetType.SiegeLootTarget);
            _behaviourOwner.SetVar(_description.AlarmVar, 1.0);
            _location.RaidObjects[TargetType.Loot].Add(_targetBuilding);
        }

        // PORTED_RVA: 0x46a0cbc
        public SiegeLootTargetTreeNode()
        {
        }
    }
}
