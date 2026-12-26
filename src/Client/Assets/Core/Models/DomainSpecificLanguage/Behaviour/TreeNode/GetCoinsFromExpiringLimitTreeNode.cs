// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.GetCoinsFromExpiringLimitTreeNode
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class GetCoinsFromExpiringLimitTreeNode : BehaviourTreeNode<GetCoinsFromExpiringLimitTreeNoodeDescription>
    {
        private enum State
        {
            None = 0,
            Running = 1,
            Completed = 2,
            Failed = 3,
        }

        private IServerCommandModel _commandModel;
        private State _currentState;
        private CharacterModel _behaviourOwner;
        private IActionDescription _action;
        private Player _player;

        // PORTED_RVA: 0x468c4c8
        protected override void OnInit()
        {
            _currentState = State.None;
        }

        // PORTED_RVA: 0x468c4d0
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            _player = player;
            _action = player.References.Actions[_description.ActionId];
            if (!IsCoinActionReady() || _currentState != State.None || !player.ServerCommandModel.IsEmpty)
            {
                return EBehaviourTreeNodeResult.RUNNING;
            }

            _behaviourOwner = behaviourOwner;
            _commandModel = player.ServerCommandModel;
            Attach();
            _commandModel.AddAction(new GetCoinsFromExpiringLimitCommand(player, _description.ServerResourcePair, _description.Amount));
            _currentState = State.Running;
            return EBehaviourTreeNodeResult.RUNNING;
        }

        // PORTED_RVA: 0x468c6e8
        private bool IsCoinActionReady()
        {
            return _action != null && _player != null && _action.Check(_player);
        }

        // PORTED_RVA: 0x468c7a8
        private void Attach()
        {
            _commandModel.OnExecuted += OnExecuted;
            _commandModel.OnFailExecuted += OnFailExecuted;
        }

        // PORTED_RVA: 0x468c93c
        private void Detach()
        {
            if (_commandModel == null)
            {
                return;
            }

            _commandModel.OnExecuted -= OnExecuted;
            _commandModel.OnFailExecuted -= OnFailExecuted;
            _commandModel = null;
        }

        // PORTED_RVA: 0x468caf8
        private void OnExecuted()
        {
            _behaviourOwner.SetVar(_description.ActionStatusVar, 1.0);
            _currentState = State.Completed;
            if (IsCoinActionReady())
            {
                _action.Make(_player);
            }

            Detach();
        }

        // PORTED_RVA: 0x468cbe4
        private void OnFailExecuted()
        {
            _currentState = State.Failed;
            Detach();
        }

        // PORTED_RVA: 0x468cbf0
        protected override void OnDispose()
        {
            Detach();
            _player = null;
            _action = null;
            _behaviourOwner = null;
        }

        // PORTED_RVA: 0x468cc30
        public GetCoinsFromExpiringLimitTreeNode()
        {
        }
    }
}
