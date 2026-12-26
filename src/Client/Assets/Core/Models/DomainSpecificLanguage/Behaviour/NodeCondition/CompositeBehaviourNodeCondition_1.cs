// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.CompositeBehaviourNodeCondition`1
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public abstract class CompositeBehaviourNodeCondition<T> : BehaviourNodeCondition<T> where T : class, ICompositeBehaviourNodeConditionDescription
    {
        protected readonly IList<IBehaviourNodeCondition> _conditions;

        // PORTED_RVA: 0x82397fc
        protected override void OnInit()
        {
            foreach (IBehaviourNodeConditionDescription conditionDescr in _description.Conditions)
            {
                IBehaviourNodeCondition condition = conditionDescr.GetNodeCondition();
                condition.Init(_behaviourContext);
                _conditions.Add(condition);
            }
        }

        // PORTED_RVA: 0x8239b38
        protected override void OnDispose()
        {
            for (int i = 0; i < _conditions.Count; i++)
            {
                _conditions[i].Dispose();
                _conditions[i].Description.ReleaseNodeCondition(_conditions[i]);
            }

            _conditions.Clear();
        }

        // PORTED_RVA: 0x8239f04
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            for (int i = 0; i < _conditions.Count; i++)
            {
                _conditions[i].Update(dt, player, location, behaviourOwner);
            }
        }

        // PORTED_RVA: 0x823a0f0
        protected CompositeBehaviourNodeCondition()
        {
            _conditions = new List<IBehaviourNodeCondition>();
        }
    }
}
