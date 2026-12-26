// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.BehaviourTreeNode`1
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.Node;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public abstract class BehaviourTreeNode<T> : IBehaviourTreeNode where T : class, IBehaviourTreeNodeDescription
    {
        protected T _description;
        protected IBehaviourNodeContext _behaviourContext;

        // PORTED_RVA: 0x7fa068c
        public IBehaviourTreeNodeDescription Description
        {
            get { return _description; }
        }

        // PORTED_RVA: 0x7fa07a0
        protected BehaviourTreeNode()
        {
        }

        // PORTED_RVA: 0x7fa0694
        public void SetDescription(IBehaviourTreeNodeDescription description)
        {
            _description = (T)description;
        }

        // PORTED_RVA: 0x7fa0758
        public virtual void Skip()
        {
        }

        // PORTED_RVA: 0x7fa075c
        public virtual void UnSkip()
        {
        }

        // PORTED_RVA: 0x7fa0760
        public void Init(IBehaviourNodeContext context)
        {
            _behaviourContext = context;
            OnInit();
        }

        // PORTED_RVA: 0x7fa0788
        public void Dispose()
        {
            OnDispose();
        }

        // PORTED_RVA: 0x7fa0798
        protected virtual void OnInit()
        {
        }

        // PORTED_RVA: 0x7fa079c
        protected virtual void OnDispose()
        {
        }

        public abstract EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context);
    }
}
