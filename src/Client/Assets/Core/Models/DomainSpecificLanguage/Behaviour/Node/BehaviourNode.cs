// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.Node.BehaviourNode
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.Node
{
    public class BehaviourNode : IBehaviourNode
    {
        private readonly BehaviourNodeContext _context;
        private readonly List<KeyValuePair<string, IBehaviourNodeCondition>> _transitions;
        private IBehaviourTreeNode _behaviourTree;

        // PORTED_RVA: 0x46cbf8c
        public IBehaviourNodeDescription Description { get; private set; }

        // PORTED_RVA: 0x46cbf9c
        public void SetDescription(IBehaviourNodeDescription description)
        {
            Description = description;
        }

        // PORTED_RVA: 0x46cbfa4
        public void Init(CharacterModel behaviourOwner)
        {
            _context.Owner = behaviourOwner;
            foreach (KeyValuePair<string, IBehaviourNodeConditionDescription> pair in Description.Transitions)
            {
                _transitions.Add(new KeyValuePair<string, IBehaviourNodeCondition>(pair.Key, pair.Value.GetNodeCondition()));
            }

            for (int i = 0; i < _transitions.Count; i++)
            {
                _transitions[i].Value.Init(_context);
            }

            _behaviourTree = Description.BehaviourTree.GetNode();
            _behaviourTree.Init(_context);
        }

        // PORTED_RVA: 0x46cc664
        public void Dispose()
        {
            IBehaviourTreeNodeDescription behaviourTree = Description.BehaviourTree;
            _behaviourTree.Dispose();
            behaviourTree.ReleaseNode(_behaviourTree);

            for (int i = 0; i < _transitions.Count; i++)
            {
                _transitions[i].Value.Dispose();
                _transitions[i].Value.Description.ReleaseNodeCondition(_transitions[i].Value);
            }

            _transitions.Clear();
            _context.Owner = null;
        }

        // PORTED_RVA: 0x46cca38
        public string Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            _context.DeltaTime = dt;
            if (Description.CheckBefore)
            {
                string transition = CheckTransitions(dt, player, location, behaviourOwner);
                if (!string.IsNullOrEmpty(transition))
                {
                    return transition;
                }
            }

            _context.BehaviourResult = _behaviourTree.Update(player, location, behaviourOwner, context);
            if (!Description.CheckBefore)
            {
                string transition = CheckTransitions(dt, player, location, behaviourOwner);
                if (!string.IsNullOrEmpty(transition))
                {
                    return transition;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x46cce6c
        public void Skip()
        {
            _behaviourTree.Skip();
        }

        // PORTED_RVA: 0x46ccf10
        public void UnSkip()
        {
            _behaviourTree.UnSkip();
        }

        // PORTED_RVA: 0x46ccc70
        private string CheckTransitions(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            for (int i = 0; i < _transitions.Count; i++)
            {
                _transitions[i].Value.Update(dt, player, location, behaviourOwner);
            }

            for (int i = 0; i < _transitions.Count; i++)
            {
                if (_transitions[i].Value.Check(player, location, behaviourOwner))
                {
                    return _transitions[i].Key;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x46ccfb4
        public BehaviourNode()
        {
            _context = new BehaviourNodeContext();
            _transitions = new List<KeyValuePair<string, IBehaviourNodeCondition>>();
        }
    }
}
