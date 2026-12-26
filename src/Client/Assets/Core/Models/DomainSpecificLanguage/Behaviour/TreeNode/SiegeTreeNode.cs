// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SiegeTreeNode
using System.Collections.Generic;
using System.Linq;
using Assets.Any;
using Assets.Core.Factory;
using Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SiegeTreeNode : BehaviourTreeNode<ISiegeTreeNodeDescriptionBase>
    {
        protected ILocationAction _action;
        protected BuildingRaidTarget _targetBuilding;
        protected CharacterModel _behaviourOwner;
        protected LocationModel _location;

        // PORTED_RVA: 0x46a0d60
        protected override void OnInit()
        {
            if (_action != null)
            {
                _action.OnComplete -= OnActionComplete;
                _action = null;
            }
        }

        // PORTED_RVA: 0x46a0e74
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            _behaviourOwner = behaviourOwner;
            _location = location;

            if (_action != null)
            {
                return behaviourOwner.States["default"].Activated ? EBehaviourTreeNodeResult.SUCCESS : EBehaviourTreeNodeResult.RUNNING;
            }

            if (!behaviourOwner.States["default"].Activated)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            _targetBuilding = GetTargetBuilding(behaviourOwner);
            if (_targetBuilding == null)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            IReadOnlyDictionary<string, IntPrivate> tools = _targetBuilding.Building.Description.DestructTools.Get(location);
            if (tools.Count == 0)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            if (!FindTool(tools, behaviourOwner, out IInventoryStack toolStack, out IInventoryCell toolCell))
            {
                string toolId = tools.Keys.First();
                InventoryStackDescription stackDescription = player.References.InventoryStacks[toolId];
                toolStack = FactoryManager.Factory.Build<IInventoryStack>(stackDescription.Type, new object[] { stackDescription.Id, stackDescription, new Dictionary<string, object>() });
                behaviourOwner.Inventories.Add(toolStack);
            }

            if (toolStack.Id == "c4_explosive")
            {
                LocationActionDescriptionBase descr = player.References.LocationActions["start_siege_c4"];
                _action = FactoryManager.Factory.Build<ILocationAction>(descr.Type, new object[] { descr, context, behaviourOwner, _targetBuilding.Building });
                _action.OnComplete += OnActionC4Complete;
            }
            else
            {
                LocationActionDescriptionBase descr = player.References.LocationActions["siege"];
                _action = FactoryManager.Factory.Build<ILocationAction>(descr.Type, new object[] { descr, context, behaviourOwner, _targetBuilding.Building });
                _action.OnComplete += OnActionComplete;
            }

            location.Actions.AddAction(_action);
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x46a24ec
        protected virtual BuildingRaidTarget GetTargetBuilding(CharacterModel behaviourOwner)
        {
            return behaviourOwner.GetTarget<BuildingRaidTarget>(TargetType.Siege);
        }

        // PORTED_RVA: 0x46a2540
        private void OnActionComplete(ILocationAction action)
        {
            _action.OnComplete -= OnActionComplete;
            AfterActionComplete(_targetBuilding.Building.IsBroken);
        }

        // PORTED_RVA: 0x46a26cc
        protected virtual void AfterActionComplete(bool isBroken)
        {
            if (!isBroken)
            {
                _action = null;
                return;
            }

            _behaviourOwner.ClearTarget(TargetType.Siege);
        }

        // PORTED_RVA: 0x46a26f8
        private void OnActionC4Complete(ILocationAction action)
        {
            _action.OnComplete -= OnActionC4Complete;
            AfterC4Action();
        }

        // PORTED_RVA: 0x46a2800
        protected virtual void AfterC4Action()
        {
            _behaviourOwner.ClearTarget(TargetType.Siege);
            _behaviourOwner.SetVar(_description.AlarmVar, 1.0);
        }

        // PORTED_RVA: 0x46a1ac4
        private bool FindTool(IReadOnlyDictionary<string, IntPrivate> tools, CharacterModel character, out IInventoryStack toolStack, out IInventoryCell toolCell)
        {
            toolStack = null;
            toolCell = null;
            if (tools.Count == 0)
            {
                return false;
            }

            MergeEnumerable<IInventory> inventories = new MergeEnumerable<IInventory>(character.Equip.InventoryParts, character.Inventories.InventoryParts);
            foreach (KeyValuePair<string, IntPrivate> tool in tools)
            {
                foreach (IInventory inventory in inventories)
                {
                    for (int i = 0; i < inventory.Cells.Count; i++)
                    {
                        IInventoryCell cell = inventory.Cells[i];
                        if (!cell.IsEmpty() && tool.Key == cell.Stack.Id)
                        {
                            toolStack = cell.Stack;
                            toolCell = cell;
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        // PORTED_RVA: 0x46a0cc0
        public SiegeTreeNode()
        {
        }
    }
}
