// PORTED_CLASS: Assets.Core.Models.Builder.RaidGraph.GraphNode
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;

namespace Assets.Core.Models.Builder.RaidGraph
{
    public class GraphNode
    {
        private int _id;
        private readonly global::Assets.Core.Models.Randoms.IRandomModel _random;
        private readonly global::Assets.Core.Models.Builder.RaidGraph.RaidGrid _grid;
        private readonly global::Client.Models.References.References _references;
        private readonly global::Assets.Core.Models.Users.LocationModel _location;
        private readonly global::Assets.Core.Models.Builder.IBuilderModel _builderModel;
        private global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition>> _transitions;

        public bool IsBlockedNode
        {
            // PORTED_RVA: 0x5ec4d00
            get => _transitions.Count == 0 && _id != 0;
        }

        public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition>> Transitions
        {
            // PORTED_RVA: 0x5ec4d6c
            get => _transitions;
        }

        public int Id
        {
            // PORTED_RVA: 0x5ec4d74
            get => _id;
        }

        // PORTED_RVA: 0x5ec2c0c
        public GraphNode(int id, global::Assets.Core.Models.Randoms.IRandomModel random, global::Assets.Core.Models.Builder.RaidGraph.RaidGrid grid, global::Client.Models.References.References references, global::Assets.Core.Models.Users.LocationModel location)
        {
            _id = id;
            _random = random;
            _grid = grid;
            _references = references;
            _location = location;
            _builderModel = location.BuilderModel;
            _transitions = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition>>();
        }

        // PORTED_RVA: 0x5ec2c8c
        public void AddTransition(global::Assets.Core.Models.Builder.RaidGraph.GridTransition transition)
        {
            int neighborId = transition.Node1.Color == _id ? transition.Node2.Color : transition.Node1.Color;
            AddTransition(neighborId, transition);
        }

        // PORTED_RVA: 0x5ec2c8c
        private void AddTransition(int neighborId, global::Assets.Core.Models.Builder.RaidGraph.GridTransition transition)
        {
            if (!_transitions.TryGetValue(neighborId, out var set) || set == null)
            {
                set = new global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition>();
                _transitions[neighborId] = set;
            }
            set.Add(transition);
        }

        // PORTED_RVA: 0x5ec2d9c
        public void RemoveTransitions(global::Assets.Core.Models.Builder.RaidGraph.GridTransition transition)
        {
            if (_transitions.ContainsKey(transition.Node1.Color))
            {
                _transitions.Remove(transition.Node1.Color);
            }
            else if (_transitions.ContainsKey(transition.Node2.Color))
            {
                _transitions.Remove(transition.Node2.Color);
            }
        }

        // PORTED_RVA: 0x5ec2e84
        public global::Assets.Core.Models.Builder.RaidGraph.GridTransition Move(global::Assets.Core.Models.Builder.RaidGraph.RaidGraph graph, global::Assets.Core.Models.Builder.RaidGraph.Raid raid, global::System.Collections.Generic.HashSet<string> toolsSet)
        {
            var possibleMoves = GetPossibleMoves(raid, graph, toolsSet, MoveTransitionCheck);
            var move = GetRandomMove(possibleMoves);
            if (move == null)
            {
                return null;
            }
            if (raid.Power.AttackPower <= 0f)
            {
                return null;
            }
            var transition = move.Transition;
            transition.AddPathFromMove(move, graph, _location, global::UnityEngine.Color.magenta);
            transition.Execute(raid, _location, (float)move.PathPower);
            MoveToNextRoom(graph, transition);
            return transition;
        }

        // PORTED_RVA: 0x5ec3950
        public global::Assets.Core.Models.Builder.RaidGraph.GridTransition FakeMove(global::Assets.Core.Models.Builder.RaidGraph.RaidGraph graph, global::Assets.Core.Models.Builder.RaidGraph.Raid raid, global::System.Collections.Generic.HashSet<string> toolsSet)
        {
            var possibleMoves = GetPossibleMoves(raid, graph, toolsSet, FakeMoveTransitionCheck);
            var move = GetRandomMove(possibleMoves);
            if (move == null)
            {
                return null;
            }
            if (raid.Power.AttackPower <= 0f)
            {
                return null;
            }
            var transition = move.Transition;
            transition.AddPathFromMove(move, graph, _location, global::UnityEngine.Color.blue);
            transition.FakeExecute(raid, _location, (float)move.PathPower);
            return transition;
        }

        // PORTED_RVA: 0x5ec3b04
        private bool MoveTransitionCheck(double fullTransitionPower, double visualTransitionPower, global::Assets.Core.Models.Builder.RaidGraph.Raid raid, global::System.Collections.Generic.HashSet<string> wallTools, global::System.Collections.Generic.HashSet<string> toolsSet)
        {
            if (fullTransitionPower <= 0.0 || fullTransitionPower > raid.Power.AttackPower)
            {
                return false;
            }
            return CheckWallTools(wallTools, toolsSet);
        }

        // PORTED_RVA: 0x5ec3b4c
        private bool CheckWallTools(global::System.Collections.Generic.HashSet<string> wallTools, global::System.Collections.Generic.HashSet<string> toolsSet)
        {
            if (wallTools.Count == 0)
            {
                return true;
            }
            foreach (string tool in wallTools)
            {
                if (toolsSet.Contains(tool))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5ec3ccc
        private bool FakeMoveTransitionCheck(double fullTransitionPower, double visualTransitionPower, global::Assets.Core.Models.Builder.RaidGraph.Raid raid, global::System.Collections.Generic.HashSet<string> wallTools, global::System.Collections.Generic.HashSet<string> toolsSet)
        {
            float attackPower = raid.Power.AttackPower;
            if (visualTransitionPower <= attackPower && attackPower < fullTransitionPower)
            {
                return CheckWallTools(wallTools, toolsSet);
            }
            return false;
        }

        // PORTED_RVA: 0x5ec38e0
        private void MoveToNextRoom(global::Assets.Core.Models.Builder.RaidGraph.RaidGraph graph, global::Assets.Core.Models.Builder.RaidGraph.GridTransition transition)
        {
            var nextNode = graph.GetNode(transition.Node2.Color);
            graph.AddOpennedRoom(nextNode.Id);
            graph.RemoveSuchTransitions(transition);
            AddTransitionsFromNode(nextNode);
        }

        // PORTED_RVA: 0x5ec35d0
        private global::Assets.Core.Models.Builder.RaidGraph.RaidPathMoveToTransition GetRandomMove(global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.RaidPathMoveToTransition> possibleMoves)
        {
            if (possibleMoves.Count <= 0)
            {
                return null;
            }
            return possibleMoves[_random.FromRange(0, possibleMoves.Count)];
        }

        // PORTED_RVA: 0x5ec2fbc
        private global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.RaidPathMoveToTransition> GetPossibleMoves(global::Assets.Core.Models.Builder.RaidGraph.Raid raid, global::Assets.Core.Models.Builder.RaidGraph.RaidGraph graph, global::System.Collections.Generic.HashSet<string> toolsSet, global::Assets.Core.Models.Builder.RaidGraph.TransitionPathCheck Check)
        {
            var result = new global::System.Collections.Generic.List<global::Assets.Core.Models.Builder.RaidGraph.RaidPathMoveToTransition>();
            var filtered = FilterByWall(raid, _transitions);
            var gridPath = new global::Assets.Core.Models.Builder.RaidGraph.RaidGridPath(graph.OpennedGridNodes, _references, _builderModel, _grid.EmptyCell);
            gridPath.CalculatePathes(graph.CurrentGridNode);
            double minPower = double.PositiveInfinity;
            foreach (var kvp in filtered)
            {
                var priorityTransitions = GetWallPriorityTransitions(kvp.Value);
                foreach (var transition in priorityTransitions)
                {
                    var pathNode = gridPath.GetPathNode(transition.Node1);
                    double pathPower = pathNode != null ? pathNode.PathPowerFromStart : double.PositiveInfinity;
                    double fullTransitionPower = pathPower + transition.FullPower;
                    double visualTransitionPower = pathPower + transition.VisiblePower;
                    var wallTools = transition.GetWallTools(_location);
                    if (Check(fullTransitionPower, visualTransitionPower, raid, wallTools, toolsSet))
                    {
                        if (visualTransitionPower < minPower)
                        {
                            minPower = visualTransitionPower;
                            result.Clear();
                            result.Add(new global::Assets.Core.Models.Builder.RaidGraph.RaidPathMoveToTransition(transition, pathNode));
                        }
                        else if (Math.Abs(visualTransitionPower - minPower) < 0.001f)
                        {
                            result.Add(new global::Assets.Core.Models.Builder.RaidGraph.RaidPathMoveToTransition(transition, pathNode));
                        }
                    }
                }
            }
            return result;
        }

        // PORTED_RVA: 0x5ec4190
        private global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition>> FilterByWall(global::Assets.Core.Models.Builder.RaidGraph.Raid raid, global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition>> graphTransitions)
        {
            var filtered = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition>>();
            foreach (var kvp in graphTransitions)
            {
                foreach (var transition in kvp.Value)
                {
                    if (transition.HasWall && transition.VisiblePower <= raid.Power.AttackPower)
                    {
                        filtered[kvp.Key] = kvp.Value;
                    }
                }
            }
            return filtered.Count != 0 ? filtered : graphTransitions;
        }

        // PORTED_RVA: 0x5ec469c
        private global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition> GetWallPriorityTransitions(global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition> transitions)
        {
            var result = new global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition>();
            foreach (var transition in transitions)
            {
                if (transition.HasWall)
                {
                    result.Add(transition);
                }
            }
            return result.Count != 0 ? result : transitions;
        }

        // PORTED_RVA: 0x5ec4030
        private void AddTransitionsFromNode(global::Assets.Core.Models.Builder.RaidGraph.GraphNode node)
        {
            foreach (var kvp in node.Transitions)
            {
                if (_id != kvp.Key)
                {
                    AddTransitions(kvp.Key, kvp.Value);
                }
            }
        }

        // PORTED_RVA: 0x5ec4bc8
        private void AddTransitions(int key, global::System.Collections.Generic.HashSet<global::Assets.Core.Models.Builder.RaidGraph.GridTransition> value)
        {
            foreach (var transition in value)
            {
                AddTransition(key, transition);
            }
        }
    }
}
