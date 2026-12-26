// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourTreeContext
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Battle
{
    public class BehaviourTreeContext
    {
        public BehaviourTreeDescription TreeDescription;
        private readonly IEntityContext _entityContext;
        private HashSet<int> _previousRun = new HashSet<int>();
        private HashSet<int> _currentRun = new HashSet<int>();
        private Dictionary<int, BehaviourNodeStatus> _currentStatus = new Dictionary<int, BehaviourNodeStatus>();
        private Dictionary<int, BehaviourNodeStatus> _previousStatus = new Dictionary<int, BehaviourNodeStatus>();

        // PORTED_RVA: 0x4a42914
        public Player Player => _entityContext.Player;

        // PORTED_RVA: 0x4a423e0
        public BehaviourTreeContext(IEntityContext entityContext, BehaviourTreeDescription treeDescription)
        {
            _entityContext = entityContext;
            TreeDescription = treeDescription;
        }

        // PORTED_RVA: 0x4a429b8
        public void AddCurrentNode(IBehaviourNodeDescription nodeDescription)
        {
            _currentRun.Add(nodeDescription.IntId);
        }

        // PORTED_RVA: 0x4a42a84
        public void AddNodeStatus(IBehaviourNodeDescription nodeDescription, BehaviourNodeStatus status)
        {
            _currentStatus[nodeDescription.IntId] = status;
        }

        // PORTED_RVA: 0x4a42894
        public BehaviourNodeStatus GetNodeStatus(int nodeId)
        {
            return _currentStatus.TryGetValue(nodeId, out BehaviourNodeStatus status) ? status : BehaviourNodeStatus.Resting;
        }

        // PORTED_RVA: 0x4a42b60
        public bool ContainsPrevRun(IBehaviourNodeDescription nodeDescription)
        {
            return _previousRun.Contains(nodeDescription.IntId);
        }

        // PORTED_RVA: 0x4a42610
        public void SetNewRun()
        {
            HashSet<int> prevRun = _previousRun;
            _previousRun = _currentRun;
            _currentRun = prevRun;
            _currentRun.Clear();

            Dictionary<int, BehaviourNodeStatus> prevStatus = _previousStatus;
            _previousStatus = _currentStatus;
            _currentStatus = prevStatus;
            _currentStatus.Clear();
        }

        // PORTED_RVA: 0x4a42828
        public bool IsRunNode(int id)
        {
            return _previousRun.Contains(id);
        }
    }
}
