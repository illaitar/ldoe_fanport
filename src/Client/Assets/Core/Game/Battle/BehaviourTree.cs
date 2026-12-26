// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourTree
using Assets.Core.Models.Entity;

namespace Assets.Core.Game.Battle
{
    public class BehaviourTree
    {
        private readonly IEntityContext _entityContext;
        private readonly BehaviourTreeContext _treeContext;

        // PORTED_RVA: 0x4a422ec
        public string Id => TreeDescription.Id;

        // PORTED_RVA: 0x4a42304
        public BehaviourTreeDescription TreeDescription { get; }

        // PORTED_RVA: 0x4a4230c
        public int Priority { get; private set; }

        // PORTED_RVA: 0x4a4231c
        public BehaviourTree(BehaviourTreeDescription treeDescription, IEntityContext entityContext)
        {
            TreeDescription = treeDescription;
            Priority = treeDescription.TreePriority;
            _entityContext = entityContext;
            _treeContext = new BehaviourTreeContext(entityContext, treeDescription);
        }

        // PORTED_RVA: 0x4a42520
        public void SetPriority(int priority)
        {
            Priority = priority;
        }

        // PORTED_RVA: 0x4a42528
        public bool Run()
        {
            _treeContext.SetNewRun();
            return TreeDescription.Nodes[0].Run(_treeContext);
        }

        // PORTED_RVA: 0x4a426d0
        public void RefreshRun()
        {
            _treeContext.SetNewRun();
        }

        // PORTED_RVA: 0x4a426e4
        public bool Exit()
        {
            return TreeDescription.Exit(new BehaviourTreeContext(_entityContext, TreeDescription));
        }

        // PORTED_RVA: 0x4a42814
        public bool IsChildNodeRun(int id)
        {
            return _treeContext.IsRunNode(id);
        }

        // PORTED_RVA: 0x4a42880
        public BehaviourNodeStatus GetNodeStatus(int id)
        {
            return _treeContext.GetNodeStatus(id);
        }
    }
}
