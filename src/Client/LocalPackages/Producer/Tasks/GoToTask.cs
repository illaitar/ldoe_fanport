// PORTED_CLASS: LocalPackages.Producer.Tasks.GoToTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public sealed class GoToTask : ProducerTask<GoToTaskDescription>
    {
        private readonly List<string> _objectives = new List<string>();
        private ProducerBranch _region;

        // PORTED_RVA: 0x4799b00
        public override bool IsInstant => true;

        // PORTED_RVA: 0x4799a4c
        public GoToTask(GoToTaskDescription description, IProducerContext context) : base(description, context)
        {
        }

        // PORTED_RVA: 0x4799b08
        internal override void OnGraphCompiled(CompiledProducerGraph graph, int nodeIndex)
        {
            _objectives.Clear();
            _region = default;

            IList<IProducerTaskDescription> tasks = RuntimeProducer?.Description?.Tasks;
            if (tasks == null || graph == null || !graph.TryGetNodeIndex(Description.TargetNodeId, out int targetIndex))
            {
                return;
            }

            bool[] reachable = new bool[tasks.Count];
            Stack<int> stack = new Stack<int>();
            stack.Push(targetIndex);
            while (stack.Count > 0)
            {
                int current = stack.Pop();
                if (current >= 0 && current < reachable.Length && !reachable[current])
                {
                    reachable[current] = true;
                    if (tasks[current] is ObjectiveTaskDescription objectiveTask && !string.IsNullOrEmpty(objectiveTask.Objective))
                    {
                        _objectives.Add(objectiveTask.Objective);
                    }

                    bool isLoop = tasks[current] is LoopTaskDescription;
                    int outgoingCount = graph.GetOutgoingCount(current);
                    for (int i = 0; i < outgoingCount; i++)
                    {
                        if (isLoop || !ProducerBranchPorts.IsBranchPort(graph.GetOutgoingPort(current, i).Name))
                        {
                            stack.Push(graph.GetOutgoingTargetIndex(current, i));
                        }
                    }
                }
            }

            reachable[nodeIndex] = false;
            _region = new ProducerBranch(reachable);
        }

        // PORTED_RVA: 0x479a0f4
        public override string GetRuntimeDisplayValue()
        {
            return "↩ " + Description.Task;
        }

        // PORTED_RVA: 0x479a168
        protected override void OnStart()
        {
            if (!_region.IsEmpty)
            {
                RuntimeProducer.StopRegion(_region);
                IProducerObjectives objectives = ObjectiveBinding.Objectives;
                for (int i = 0; i < _objectives.Count; i++)
                {
                    objectives?.Find(_objectives[i])?.Reset();
                }

                Complete(GoToTaskDescription.OutFlowPort);
            }
            else
            {
                Complete();
            }
        }
    }
}
