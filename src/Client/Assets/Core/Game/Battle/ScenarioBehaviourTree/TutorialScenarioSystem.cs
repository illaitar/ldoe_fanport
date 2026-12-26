// PORTED_CLASS: Assets.Core.Game.Battle.ScenarioBehaviourTree.TutorialScenarioSystem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Linq;
using Assets.Core.Ecs.System;

namespace Assets.Core.Game.Battle.ScenarioBehaviourTree
{
    public class TutorialScenarioSystem : RateSystem<BehaviourTree>
    {
        // PORTED_RVA: 0x4a797e0
        public BehaviourTree PrioritizedScenario { get; private set; }

        // PORTED_RVA: 0x4a77ea0
        public TutorialScenarioSystem()
            : base("tutorial_scenario", 10f)
        {
        }

        // PORTED_RVA: 0x4a797f0
        protected override void OnItemAdded(BehaviourTree item)
        {
            UpdateHighestPriorityScenario();
        }

        // PORTED_RVA: 0x4a79998
        protected override void Update(BehaviourTree tree, double deltaTime)
        {
            if (PrioritizedScenario == tree)
            {
                tree.Run();
            }
        }

        // PORTED_RVA: 0x4a799c0
        protected override void OnItemRemoved(BehaviourTree tree)
        {
            if (PrioritizedScenario == tree)
            {
                PrioritizedScenario = null;
                UpdateHighestPriorityScenario();
            }
            RefreshItems();
        }

        // PORTED_RVA: 0x4a799f4
        private void RefreshItems()
        {
            foreach (var item in _items)
            {
                item.RefreshRun();
            }
        }

        // PORTED_RVA: 0x4a79618
        public void ClearScenario(string idToRemove)
        {
            var scenario = _items.FirstOrDefault(item => item.Id == idToRemove);
            if (scenario != null)
            {
                Remove(scenario);
                scenario.Exit();
            }
        }

        // PORTED_RVA: 0x4a78e18
        public void PrioritizeScenario(string scenarioId)
        {
            var target = _items.LastOrDefault(item => item.Id == scenarioId && !_removedHash.Contains(item));
            if (target == null)
            {
                return;
            }
            var others = _items.Where(item => item != target && !_removedHash.Contains(item)).ToList();
            if (others.Count > 0)
            {
                int minPriority = others.Min(item => item.Priority);
                target.SetPriority(Math.Min(target.Priority, minPriority - 1));
            }
            UpdateHighestPriorityScenario();
        }

        // PORTED_RVA: 0x4a797f4
        private void UpdateHighestPriorityScenario()
        {
            PrioritizedScenario = _items
                .Where(item => !_removedHash.Contains(item))
                .OrderBy(item => item.Priority)
                .FirstOrDefault();
        }
    }
}
