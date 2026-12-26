// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerNodeSet
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Validation;

namespace LocalPackages.Producer.Runtime
{
    internal sealed class ProducerNodeSet
    {
        private static readonly ConditionalWeakTable<IProducerDescription, CompiledProducerGraph> GraphCache = new ConditionalWeakTable<IProducerDescription, CompiledProducerGraph>();
        private static readonly ConditionalWeakTable<IProducerDescription, CompiledProducerGraph>.CreateValueCallback CompileGraph = CompiledProducerGraph.Compile;
        private readonly List<ProducerTask> _nodes = new List<ProducerTask>();
        private readonly Dictionary<string, ProducerTask> _byId = new Dictionary<string, ProducerTask>();
        private readonly Dictionary<string, IProducerValueNode> _valueNodes = new Dictionary<string, IProducerValueNode>();

        // PORTED_RVA: 0x5f05e1c
        public IReadOnlyList<ProducerTask> Nodes => _nodes;

        // PORTED_RVA: 0x5f05e24
        // PORTED_RVA: 0x5f05e2c
        public CompiledProducerGraph Graph { get; private set; }

        // PORTED_RVA: 0x5f06ff4
        public ProducerNodeSet()
        {
        }

        // PORTED_RVA: 0x5f05e34
        public bool TryBuild(
            IProducerDescription description,
            Producer.ProducerTaskFactory factory,
            Producer owner,
            ProducerOutputStore outputs,
            Action<ProducerTask> onNodeCreated,
            out ProducerFailure? failure)
        {
            _nodes.Clear();
            _byId.Clear();
            _valueNodes.Clear();

            IList<IProducerTaskDescription> tasks = description.Tasks;
            for (int i = 0; i < tasks.Count; i++)
            {
                IProducerTaskDescription taskDescription = tasks[i];
                ProducerTask task = factory(taskDescription.Type, taskDescription, owner.Context);
                if (task == null)
                {
                    failure = new ProducerFailure(
                        "factory_returned_null",
                        "Build",
                        taskDescription.Id,
                        "фабрика нод вернула null для '" + taskDescription.Type + "'");
                    return false;
                }

                bool isValueDescription = ProducerNodeSchema.IsValueNode(taskDescription.GetType());
                bool isValueNode = task is IProducerValueNode;
                if (isValueDescription != isValueNode)
                    throw new InvalidOperationException("Признак ValueNode в description не совпадает с реализацией runtime-ноды");

                task.SetRuntimeOwner(owner, _nodes.Count);
                task.SetOutputStore(outputs);
                onNodeCreated(task);
                _nodes.Add(task);

                string id = taskDescription.Id;
                if (!string.IsNullOrEmpty(id))
                {
                    _byId[id] = task;
                    if (task is IProducerValueNode valueNode)
                        _valueNodes[id] = valueNode;
                }
            }

            Graph = GraphCache.GetValue(description, CompileGraph);
            for (int i = 0; i < _nodes.Count; i++)
            {
                _nodes[i].SetValueNodes(_valueNodes);
                _nodes[i].OnGraphCompiled(Graph, i);
            }

            failure = null;
            return true;
        }

        // PORTED_RVA: 0x5f06d98
        public ProducerTask Find(string taskId)
        {
            if (string.IsNullOrEmpty(taskId))
                return null;

            return _byId.TryGetValue(taskId, out ProducerTask task) ? task : null;
        }

        // PORTED_RVA: 0x5f06e08
        public bool IsIndex(int index)
        {
            return index >= 0 && index < _nodes.Count;
        }

        // PORTED_RVA: 0x5f06e68
        public bool TryGetOwnedIndex(ProducerTask task, out int index)
        {
            index = -1;
            if (task == null)
                return false;

            index = task.RuntimeIndex;
            if (!IsIndex(index))
                return false;

            return _nodes[index] == task;
        }

        // PORTED_RVA: 0x5f06f00
        public bool TryGetNext(int index, FlowPort port, out int nextIndex)
        {
            nextIndex = -1;
            if (Graph == null)
                return false;

            return Graph.TryGetNextTaskIndex(index, port, _nodes.Count, out nextIndex);
        }

        // PORTED_RVA: 0x5f06f8c
        public int IndexOf(string taskId)
        {
            if (Graph == null || string.IsNullOrEmpty(taskId))
                return -1;

            return Graph.TryGetNodeIndex(taskId, out int index) ? index : -1;
        }
    }
}
