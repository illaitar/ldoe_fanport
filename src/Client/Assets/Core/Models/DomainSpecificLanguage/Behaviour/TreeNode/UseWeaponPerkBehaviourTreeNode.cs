// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.UseWeaponPerkBehaviourTreeNode
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.WeaponSlots;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class UseWeaponPerkBehaviourTreeNode : BehaviourTreeNode<UseWeaponPerkBehaviourTreeNodeDescription>
    {
        private bool _started;
        private bool _skip;

        // PORTED_RVA: 0x46a5800
        protected override void OnInit()
        {
            _started = false;
            _skip = false;
        }

        // PORTED_RVA: 0x46a5808
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (_skip)
            {
                return EBehaviourTreeNodeResult.RUNNING;
            }

            if (_started)
            {
                return behaviourOwner.States["default"].Activated ? EBehaviourTreeNodeResult.SUCCESS : EBehaviourTreeNodeResult.RUNNING;
            }

            if (!behaviourOwner.States["default"].Activated)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            if (behaviourOwner.WeaponCell.Stack == null)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddEntity("location", location);
            arguments.AddEntity("character", behaviourOwner);

            WeaponInventoryStack weaponStack = (WeaponInventoryStack)behaviourOwner.WeaponCell.Stack;
            string actionId = null;
            foreach (KeyValuePair<string, WeaponSlot> kvp in weaponStack.Slots)
            {
                string perkId = kvp.Value.CurrentModule.GetPerkId(player, arguments);
                if (!string.IsNullOrEmpty(perkId))
                {
                    actionId = ((PlayerWeaponPerkDescription)context.References.PlayerPerks.Perks[perkId]).ActionId;
                    break;
                }
            }

            if (string.IsNullOrEmpty(actionId))
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            LocationActionDescriptionBase descr = player.References.LocationActions[actionId];
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(descr.Type, new object[] { descr, context, behaviourOwner, GetTarget(player, location, behaviourOwner) });
            location.Actions.AddAction(action);

            if (_description.SendAnalytics)
            {
                player.Context.AnalyticsManager.CustomTrack(true, true, _description.AnalyticsCategory, "active_module", location.Description.Id, 1, actionId);
            }

            _started = true;
            return EBehaviourTreeNodeResult.RUNNING;
        }

        // PORTED_RVA: 0x46a6294
        public override void Skip()
        {
            _skip = true;
        }

        // PORTED_RVA: 0x46a62a0
        public override void UnSkip()
        {
            _skip = false;
        }

        // PORTED_RVA: 0x46a61e8
        private CharacterModel GetTarget(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            if (behaviourOwner.TargetPlayer)
            {
                return player.Character;
            }

            if (string.IsNullOrEmpty(behaviourOwner.TargetIndex))
            {
                return null;
            }

            return location.Characters.GetItem(behaviourOwner.TargetIndex);
        }

        // PORTED_RVA: 0x46a62a8
        public UseWeaponPerkBehaviourTreeNode()
        {
        }
    }
}
