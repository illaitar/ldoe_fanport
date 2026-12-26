// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.BehaviourNodeCondition`1
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.Node;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public abstract class BehaviourNodeCondition<T> : IBehaviourNodeCondition where T : class, IBehaviourNodeConditionDescription
    {
        protected T _description;
        protected IBehaviourNodeContext _behaviourContext;

        // PORTED_RVA: 0x7fa0414
        public IBehaviourNodeConditionDescription Description => _description;

        // PORTED_RVA: 0x7fa041c
        public void Init(IBehaviourNodeContext context)
        {
            _behaviourContext = context;
            OnInit();
        }

        // PORTED_RVA: 0x7fa0440
        public void Dispose()
        {
            OnDispose();
        }

        // PORTED_RVA: 0x7fa044c
        protected virtual void OnInit()
        {
        }

        // PORTED_RVA: 0x7fa0450
        protected virtual void OnDispose()
        {
        }

        public abstract bool Check(Player player, LocationModel location, CharacterModel behaviourOwner);

        public abstract void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner);

        // PORTED_RVA: 0x7fa0454
        public void SetDescription(IBehaviourNodeConditionDescription description)
        {
            _description = (T)description;
        }

        // PORTED_RVA: 0x7fa0518
        protected BehaviourNodeCondition()
        {
        }
    }
}
