// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.StateMachineBehaviour
using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.Node;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class StateMachineBehaviour : Behaviour<StateMachineBehaviourDescription>
    {
        private readonly IDictionary<string, IBehaviourNode> _nodes = new Dictionary<string, IBehaviourNode>();

        // PORTED_RVA: 0x467ba98
        public event Action<string> NodeChanged;

        // PORTED_RVA: 0x467bbf8
        public string CurrentNode { get; private set; }

        // PORTED_RVA: 0x467bc08
        public override bool RunOnPlayerDeath
        {
            get { return Description.RunOnPlayerDeath; }
        }

        // PORTED_RVA: 0x467bc50
        public StateMachineBehaviour(StateMachineBehaviourDescription description)
            : base(description)
        {
        }

        // PORTED_RVA: 0x467bcfc
        protected override void OnInit()
        {
            _nodes.Clear();
            foreach (KeyValuePair<string, IBehaviourNodeDescription> pair in Description.Nodes)
            {
                _nodes.Add(pair.Key, pair.Value.GetNode());
            }

            CurrentNode = Description.StartNode;
            _nodes[CurrentNode].Init(Owner);
        }

        // PORTED_RVA: 0x467c26c
        public override void Update(double dt, Player player, LocationModel location, CharacterModel character, BattleContext battleContext)
        {
            string nextNode = _nodes[CurrentNode].Update(dt, player, location, character, battleContext);
            if (string.IsNullOrEmpty(nextNode))
            {
                return;
            }

            _nodes[CurrentNode].Dispose();
            CurrentNode = nextNode;
            _nodes[CurrentNode].Init(Owner);
            NodeChanged?.Invoke(CurrentNode);
        }

        // PORTED_RVA: 0x467c5d8
        public void SetNode(string nodeKey)
        {
            _ = _nodes[nodeKey];
            _nodes[CurrentNode].Dispose();
            CurrentNode = nodeKey;
            _nodes[CurrentNode].Init(Owner);
            NodeChanged?.Invoke(CurrentNode);
        }

        // PORTED_RVA: 0x467c890
        public override void Reset()
        {
            if (Inited)
            {
                _nodes[CurrentNode].Dispose();
                _nodes[Description.StartNode].Init(Owner);
            }
            CurrentNode = Description.StartNode;
        }

        // PORTED_RVA: 0x467cad4
        public override void Skip()
        {
            if (!Inited)
            {
                return;
            }
            _nodes[CurrentNode].Skip();
        }

        // PORTED_RVA: 0x467cc14
        public override void UnSkip()
        {
            if (!Inited)
            {
                return;
            }
            _nodes[CurrentNode].UnSkip();
        }

        // PORTED_RVA: 0x467cd54
        protected override void OnDispose(CharacterModel characterModel)
        {
            if (!Inited)
            {
                return;
            }

            _nodes[CurrentNode].Dispose();
            foreach (KeyValuePair<string, IBehaviourNode> pair in _nodes)
            {
                pair.Value.Description.ReleaseNode(pair.Value);
            }
            _nodes.Clear();
        }
    }
}
