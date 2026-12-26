// PORTED_CLASS: Assets.Core.Models.Builder.RaidGraph.RaidGraph
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Builder.RaidGraph
{
    public class RaidGraph
    {
        private readonly global::Client.Models.References.References _references;
        private readonly global::Assets.Core.Models.Randoms.IRandomModel _random;
        private readonly global::System.Collections.Generic.Dictionary<int, global::Assets.Core.Models.Builder.RaidGraph.GraphNode> _nodes;
        private readonly global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition> _history;
        private readonly global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridNode> _opennedGridNodes;
        private global::Assets.Core.Models.Builder.RaidGraph.GraphNode _currentGraphNode;
        private global::Assets.Core.Models.Builder.RaidGraph.GridNode _currentGridNode;
        private global::Assets.Core.Models.Builder.RaidGraph.RaidGrid _grid;
        private int _lastColor;

        public global::Assets.Core.Models.Users.LocationModel Location
        {
            // PORTED_RVA: 0x5ed39a8
            get;
            // PORTED_RVA: 0x5ed39b0
            private set;
        }

        public global::Assets.Core.Models.Builder.RaidGraph.RaidGrid Grid
        {
            // PORTED_RVA: 0x5ed4308
            get => _grid;
        }

        public global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition> History
        {
            // PORTED_RVA: 0x5ed4310
            get => _history;
        }

        public global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridNode> OpennedGridNodes
        {
            // PORTED_RVA: 0x5ed4318
            get => _opennedGridNodes;
        }

        public global::System.Collections.Generic.Dictionary<int, global::Assets.Core.Models.Builder.RaidGraph.GraphNode> Nodes
        {
            // PORTED_RVA: 0x5ed4320
            get => _nodes;
        }

        public global::Assets.Core.Models.Builder.RaidGraph.GridNode CurrentGridNode
        {
            // PORTED_RVA: 0x5ed4328
            get => _currentGridNode;
            // PORTED_RVA: 0x5ed4330
            set => _currentGridNode = value;
        }

        // PORTED_RVA: 0x5eca218
        public RaidGraph(global::Client.Models.References.References references, global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Models.Randoms.IRandomModel random)
        {
            _history = new global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition>();
            _opennedGridNodes = new global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridNode>();
            _references = references;
            _random = random;
            Location = location;
            _nodes = new global::System.Collections.Generic.Dictionary<int, global::Assets.Core.Models.Builder.RaidGraph.GraphNode>();
        }

        // PORTED_RVA: 0x5eca38c
        public void Build(bool drawDebug)
        {
            DestroyPrevGrid();
            BuildGrid(drawDebug);
            PaintGrid();
            FillGraphNodes();
            SetFirstNodeAsCurrent();
            AddOpennedRoom(_nodes[0].Id);
        }

        // PORTED_RVA: 0x5ed3a70
        private void BuildGrid(bool drawDebug)
        {
            _grid = new global::Assets.Core.Models.Builder.RaidGraph.RaidGrid(_references, Location.BuilderModel, Location.Description);
            _grid.Build(drawDebug);
        }

        // PORTED_RVA: 0x5ed3b14
        private void PaintGrid()
        {
            _grid.Paint();
        }

        // PORTED_RVA: 0x5ed39b8
        private void DestroyPrevGrid()
        {
            if (_grid != null)
            {
                _grid.Destroy();
                _grid = null;
            }
            _nodes.Clear();
            _history.Clear();
        }

        // PORTED_RVA: 0x5ed4144
        private void SetCurrentNode(global::Assets.Core.Models.Builder.RaidGraph.GraphNode node)
        {
            _currentGraphNode = node;
        }

        // PORTED_RVA: 0x5ed3b28
        private void FillGraphNodes()
        {
            _nodes[0] = new global::Assets.Core.Models.Builder.RaidGraph.GraphNode(0, _random, _grid, _references, Location);
            foreach (var transitionsSet in _grid.Transitions.Values)
            {
                foreach (var transition in transitionsSet)
                {
                    if (!_nodes.TryGetValue(transition.Node1.Color, out var node1))
                    {
                        node1 = new global::Assets.Core.Models.Builder.RaidGraph.GraphNode(transition.Node1.Color, _random, _grid, _references, Location);
                        _nodes[node1.Id] = node1;
                    }
                    node1.AddTransition(transition);
                    if (!_nodes.TryGetValue(transition.Node2.Color, out var node2))
                    {
                        node2 = new global::Assets.Core.Models.Builder.RaidGraph.GraphNode(transition.Node2.Color, _random, _grid, _references, Location);
                        _nodes[node2.Id] = node2;
                    }
                    node2.AddTransition(transition.GetInverseTransition());
                }
            }
        }

        // PORTED_RVA: 0x5ecb040
        public void SetFirstNodeAsCurrent()
        {
            _currentGraphNode = _nodes[0];
            _currentGridNode = _grid.GetGridNodesByColor(0)[0];
        }

        // PORTED_RVA: 0x5ecb138
        public global::Assets.Core.Models.Builder.RaidGraph.GridTransition MoveNext(global::Assets.Core.Models.Builder.RaidGraph.Raid raid, global::System.Collections.Generic.HashSet<string> toolsSet)
        {
            var transition = _currentGraphNode.Move(this, raid, toolsSet);
            if (transition != null)
            {
                _history.Add(transition);
                _currentGridNode = transition.Node2;
            }
            return transition;
        }

        // PORTED_RVA: 0x5ece920
        public global::Assets.Core.Models.Builder.RaidGraph.GridTransition MoveNextFake(global::Assets.Core.Models.Builder.RaidGraph.Raid raid, global::System.Collections.Generic.HashSet<string> toolsSet, bool wrightToHistory = false)
        {
            var transition = _currentGraphNode.FakeMove(this, raid, toolsSet);
            if (transition != null && wrightToHistory)
            {
                _history.Add(transition);
            }
            return transition;
        }

        // PORTED_RVA: 0x5eceb68
        public void RemoveTransition(global::Assets.Core.Models.Builder.RaidGraph.GridTransition transition)
        {
            _history.Remove(transition);
        }

        // PORTED_RVA: 0x5ec3d68
        public void AddOpennedRoom(int color)
        {
            foreach (var node in _grid.GetGridNodesByColor(color))
            {
                _opennedGridNodes.Add(node);
            }
            _lastColor = color;
        }

        // PORTED_RVA: 0x5ec3ed4
        public void RemoveSuchTransitions(global::Assets.Core.Models.Builder.RaidGraph.GridTransition transition)
        {
            foreach (var node in _nodes.Values)
            {
                node.RemoveTransitions(transition);
            }
        }

        // PORTED_RVA: 0x5ed414c
        public global::Assets.Core.Models.Builder.RaidGraph.GridNode GetRandomOpennedEmptyGridNode()
        {
            var nodes = new global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.GridNode>(_opennedGridNodes);
            if (nodes.Count > 0)
            {
                while (true)
                {
                    int index = _random.FromRange(0, nodes.Count);
                    var node = nodes[index];
                    nodes.RemoveAt(index);
                    if (!node.HasFuniture && !node.HasPickupCar())
                    {
                        return node;
                    }
                    if (nodes.Count <= 0)
                    {
                        return node;
                    }
                }
            }
            return null;
        }

        // PORTED_RVA: 0x5ed4300
        public int GetCurrentColor()
        {
            return _lastColor;
        }

        // PORTED_RVA: 0x5ec3d10
        public global::Assets.Core.Models.Builder.RaidGraph.GraphNode GetNode(int id)
        {
            return _nodes[id];
        }
    }
}
