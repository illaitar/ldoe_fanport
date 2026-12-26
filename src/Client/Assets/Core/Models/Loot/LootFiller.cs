// PORTED_CLASS: Assets.Core.Models.Loot.LootFiller
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Models.Loot
{
    public static class LootFiller
    {
        public sealed class Outcome
        {
            public bool BlockedByCells;
            public bool BlockedByBudget;
            public bool BlockedByPricing;
            public bool BlockedByAcceptance;
            public bool StoppedBelow;

            // PORTED_RVA: 0x5cd6ecc
            public void Reset()
            {
                BlockedByCells = false;
                BlockedByBudget = false;
                BlockedByPricing = false;
                BlockedByAcceptance = false;
                StoppedBelow = false;
            }

            // PORTED_RVA: 0x5cd8974
            public Outcome()
            {
            }
        }

        private sealed class FillContext
        {
            public readonly List<Node> Candidates = new List<Node>();
            public readonly HashSet<string> Visited = new HashSet<string>();
            public IDictionary<string, float> Prices;
            public System.Random Random;
            public ILootCellCost CellCost;
            public List<LootFillItem> Result;
            public int MaxCells;
            public int TakenCells;
            public double Remaining;
            public double StopRemaining;
            public bool StoppedBelow;
            public bool BlockedByCells;
            public bool BlockedByBudget;
            public bool BlockedByPricing;
            public bool BlockedByAcceptance;

            // PORTED_RVA: 0x5cd6fb4
            public void Reset(IDictionary<string, float> prices, System.Random random, ILootCellCost cellCost, List<LootFillItem> result, int maxCells, double budget, double stopBelow)
            {
                Prices = prices;
                Random = random;
                CellCost = cellCost;
                Result = result;
                MaxCells = maxCells;
                TakenCells = 0;
                StoppedBelow = false;
                BlockedByCells = false;
                BlockedByBudget = false;
                BlockedByPricing = false;
                BlockedByAcceptance = false;
                Remaining = budget;
                StopRemaining = stopBelow < 1d && budget > 0d && stopBelow > 0d ? budget * stopBelow : 0d;
                Candidates.Clear();
                Visited.Clear();
            }

            // PORTED_RVA: 0x5cd7ccc
            public void ClearBlockers()
            {
                BlockedByCells = false;
                BlockedByBudget = false;
                BlockedByPricing = false;
                BlockedByAcceptance = false;
            }

            // PORTED_RVA: 0x5cd897c
            public void Release()
            {
                Prices = null;
                Random = null;
                CellCost = null;
                Result = null;
                Candidates.Clear();
                Visited.Clear();
            }

            // PORTED_RVA: 0x5cd6ed8
            public FillContext()
            {
            }
        }

        private sealed class Node
        {
            public readonly Node Parent;
            public readonly DropEntryDescription Entry;
            public List<Node> Children;
            public float DurabilityMin;
            public float DurabilityMax;
            public int Amount;
            public bool HasPrice;
            public float FullPrice;
            public float MinimalPrice;
            public float MaximalPrice;
            public int Taken;

            // PORTED_RVA: 0x5cd7b7c
            public Node(Node parent, DropEntryDescription entry)
            {
                Parent = parent;
                Entry = entry;
            }
        }

        private const int _iterationLimit = 512;
        private const float _fullDurability = 1f;
        private static readonly Dictionary<string, object> _emptyNode = new Dictionary<string, object>();
        private static readonly DropEntryDescription _rootEntry = new DropEntryDescription(string.Empty, _emptyNode);
        private static readonly FillContext _sharedContext = new FillContext();
        private static bool _isFilling;

        // PORTED_RVA: 0x5cd6cfc
        public static List<LootFillItem> Fill(LootPoolDescription pool, IDictionary<string, float> prices, IDictionary<string, StackDropListDescription> dropLists, double budget, System.Random random, ILootCellCost cellCost = default, int maxCells = 2147483647)
        {
            List<LootFillItem> result = new List<LootFillItem>();
            Fill(pool, prices, dropLists, budget, random, result, cellCost, maxCells);
            return result;
        }

        // PORTED_RVA: 0x5cd6dfc
        public static void Fill(LootPoolDescription pool, IDictionary<string, float> prices, IDictionary<string, StackDropListDescription> dropLists, double budget, System.Random random, List<LootFillItem> result, ILootCellCost cellCost = default, int maxCells = 2147483647, Outcome outcome = default)
        {
            IReadOnlyDictionary<string, DropEntryDescription> entries = pool != null ? pool.Entries : null;
            double stopBelow = pool != null ? pool.StopBelow : 0d;
            Fill(entries, prices, dropLists, budget, random, result, cellCost, maxCells, outcome, stopBelow);
        }

        // PORTED_RVA: 0x5cd509c
        public static void Fill(IReadOnlyDictionary<string, DropEntryDescription> entries, IDictionary<string, float> prices, IDictionary<string, StackDropListDescription> dropLists, double budget, System.Random random, List<LootFillItem> result, ILootCellCost cellCost = default, int maxCells = 2147483647, Outcome outcome = default, double stopBelow = 0d)
        {
            cellCost?.Reset();
            outcome?.Reset();
            if (result == null)
            {
                return;
            }

            result.Clear();
            if (entries == null || prices == null || dropLists == null || random == null)
            {
                return;
            }

            FillContext context = _isFilling ? new FillContext() : _sharedContext;
            bool wasFilling = _isFilling;
            _isFilling = true;
            try
            {
                context.Reset(prices, random, cellCost, result, maxCells, budget, stopBelow);
                Node root = BuildNode(null, _rootEntry, entries, prices, dropLists, context.Visited);
                ApplyGuarantees(root, context);
                ApplyRoulette(root, context);
                if (outcome != null)
                {
                    outcome.BlockedByCells = context.BlockedByCells;
                    outcome.BlockedByBudget = context.BlockedByBudget;
                    outcome.BlockedByPricing = context.BlockedByPricing;
                    outcome.BlockedByAcceptance = context.BlockedByAcceptance;
                    outcome.StoppedBelow = context.StoppedBelow;
                }
            }
            finally
            {
                context.Release();
                _isFilling = wasFilling;
            }
        }

        // PORTED_RVA: 0x5cd70e0
        private static Node BuildNode(Node parent, DropEntryDescription entry, IReadOnlyDictionary<string, DropEntryDescription> children, IDictionary<string, float> prices, IDictionary<string, StackDropListDescription> dropLists, HashSet<string> visited)
        {
            Node node = new Node(parent, entry);
            if (parent == null)
            {
                node.DurabilityMin = _fullDurability;
                node.DurabilityMax = _fullDurability;
            }
            else if (entry.HasDurability)
            {
                node.DurabilityMin = entry.DurabilityMin;
                node.DurabilityMax = entry.DurabilityMax;
            }
            else
            {
                node.DurabilityMin = parent.DurabilityMin;
                node.DurabilityMax = parent.DurabilityMax;
            }

            node.Amount = Math.Max(entry.Amount, 1);
            node.HasPrice = prices.TryGetValue(entry.Id, out float unitPrice);
            node.FullPrice = unitPrice * node.Amount;
            node.MinimalPrice = node.DurabilityMin * node.FullPrice;
            node.MaximalPrice = node.DurabilityMax * node.FullPrice;

            if (children == null)
            {
                return node;
            }

            node.Children = new List<Node>(children.Count);
            foreach (DropEntryDescription childEntry in children.Values)
            {
                if (dropLists.TryGetValue(childEntry.Id, out StackDropListDescription dropList))
                {
                    if (visited.Add(childEntry.Id))
                    {
                        node.Children.Add(BuildNode(node, childEntry, dropList.Entries, prices, dropLists, visited));
                        visited.Remove(childEntry.Id);
                    }
                }
                else
                {
                    node.Children.Add(BuildNode(node, childEntry, null, prices, dropLists, visited));
                }
            }

            return node;
        }

        // PORTED_RVA: 0x5cd78c8
        private static void ApplyGuarantees(Node node, FillContext context)
        {
            if (node.Children != null)
            {
                foreach (Node child in node.Children)
                {
                    if (child.Entry.MinCount > 0)
                    {
                        ApplyGuarantees(child, context);
                    }
                }
            }

            for (int i = 0; i < _iterationLimit; i++)
            {
                if (node.Taken >= node.Entry.MinCount)
                {
                    return;
                }

                if (!HasBranchRoom(node) || !TakeFrom(node, context, true))
                {
                    return;
                }
            }
        }

        // PORTED_RVA: 0x5cd7bc0
        private static bool HasBranchRoom(Node node)
        {
            while (node != null)
            {
                int maxCount = node.Entry.MaxCount;
                if (maxCount != 0 && node.Taken >= maxCount)
                {
                    return false;
                }

                node = node.Parent;
            }

            return true;
        }

        // PORTED_RVA: 0x5cd7ac8
        private static void ApplyRoulette(Node root, FillContext context)
        {
            context.ClearBlockers();
            int remainingIterations = _iterationLimit + 1;
            while (true)
            {
                double stopRemaining = context.StopRemaining;
                if (context.Remaining <= stopRemaining || --remainingIterations == 0)
                {
                    context.ClearBlockers();
                    context.StoppedBelow = context.Remaining <= stopRemaining && stopRemaining > 0d;
                    return;
                }

                context.ClearBlockers();
                if (!TakeFrom(root, context, false))
                {
                    return;
                }
            }
        }

        // PORTED_RVA: 0x5cd7c04
        private static bool TakeFrom(Node node, FillContext context, bool ignoreBudget)
        {
            while (node.Children != null)
            {
                node = PickChild(node, context, ignoreBudget);
                if (node == null)
                {
                    return false;
                }
            }

            return TakeItem(node, context, ignoreBudget);
        }

        // PORTED_RVA: 0x5cd7e98
        private static Node PickChild(Node node, FillContext context, bool ignoreBudget)
        {
            context.Candidates.Clear();
            float totalWeight = 0f;
            foreach (Node child in node.Children)
            {
                if (IsAvailable(child, context, ignoreBudget))
                {
                    context.Candidates.Add(child);
                    totalWeight += Math.Max(child.Entry.Weight, 0f);
                }
            }

            if (context.Candidates.Count == 0)
            {
                return null;
            }

            if (totalWeight <= 0f)
            {
                return context.Candidates[context.Random.Next(context.Candidates.Count)];
            }

            double roll = context.Random.NextDouble() * totalWeight;
            float cumulative = 0f;
            for (int i = 0; i < context.Candidates.Count; i++)
            {
                cumulative += Math.Max(context.Candidates[i].Entry.Weight, 0f);
                if (roll < cumulative)
                {
                    return context.Candidates[i];
                }
            }

            return context.Candidates[context.Candidates.Count - 1];
        }

        // PORTED_RVA: 0x5cd8270
        private static bool IsAvailable(Node node, FillContext context, bool ignoreBudget)
        {
            int maxCount = node.Entry.MaxCount;
            if (maxCount != 0 && node.Taken >= maxCount)
            {
                return false;
            }

            if (node.Children == null)
            {
                return IsItemAvailable(node, context, ignoreBudget);
            }

            foreach (Node child in node.Children)
            {
                if (IsAvailable(child, context, ignoreBudget))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5cd8450
        private static bool IsItemAvailable(Node node, FillContext context, bool ignoreBudget)
        {
            if (!node.HasPrice)
            {
                context.BlockedByPricing = true;
                return false;
            }

            if (!TryGetCells(node, context, out int cells))
            {
                context.BlockedByAcceptance = true;
                return false;
            }

            if (context.MaxCells - context.TakenCells < cells)
            {
                context.BlockedByCells = true;
                return false;
            }

            if (ignoreBudget)
            {
                return true;
            }

            if (cells == 0 && node.Entry.MaxCount == 0 && node.MaximalPrice <= 0f)
            {
                context.BlockedByPricing = true;
                return false;
            }

            if (context.Remaining < node.MinimalPrice)
            {
                context.BlockedByBudget = true;
                return false;
            }

            return true;
        }

        // PORTED_RVA: 0x5cd8574
        private static bool TryGetCells(Node node, FillContext context, out int cells)
        {
            if (context.CellCost == null)
            {
                cells = node.Amount;
                return true;
            }

            return context.CellCost.TryPeek(node.Entry.Id, node.Amount, out cells);
        }

        // PORTED_RVA: 0x5cd866c
        private static int Charge(Node node, FillContext context)
        {
            if (context.CellCost == null)
            {
                return node.Amount;
            }

            return context.CellCost.Commit(node.Entry.Id, node.Amount);
        }

        // PORTED_RVA: 0x5cd7cd4
        private static bool TakeItem(Node node, FillContext context, bool ignoreBudget)
        {
            if (!IsItemAvailable(node, context, ignoreBudget))
            {
                return false;
            }

            float durability = RollDurability(node, context, ignoreBudget);
            float price = durability * node.FullPrice;
            context.Result.Add(new LootFillItem(node.Entry.Id, node.Amount, durability, price));
            context.Remaining -= price;
            context.TakenCells += Charge(node, context);
            for (Node current = node; current != null; current = current.Parent)
            {
                current.Taken++;
            }

            return true;
        }

        // PORTED_RVA: 0x5cd8748
        private static float RollDurability(Node node, FillContext context, bool ignoreBudget)
        {
            float min = node.DurabilityMin;
            float max = node.DurabilityMax;
            if (min < max)
            {
                if (!ignoreBudget && node.FullPrice > 0f && context.Remaining > 0d)
                {
                    float affordable = (float)(context.Remaining / node.FullPrice);
                    if (affordable < max)
                    {
                        max = affordable < min ? min : affordable;
                    }
                }

                return min + (max - min) * (float)context.Random.NextDouble();
            }

            return min;
        }

        // PORTED_RVA: 0x5cd87e4
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _isFilling = false;
        }
    }
}
