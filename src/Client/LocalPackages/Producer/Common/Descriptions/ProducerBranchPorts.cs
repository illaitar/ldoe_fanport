// PORTED_CLASS: LocalPackages.Producer.Common.Descriptions.ProducerBranchPorts
using System;
using System.Collections.Generic;
using System.Globalization;
using Extensions;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.Descriptions
{
    public sealed class ProducerBranchPorts
    {
        public const string BodyPort = "body";
        public const string GenerationPort = "generation";
        public const string OnExitPort = "on_exit";
        public const string WatcherPrefix = "watcher_";
        public const string ProgressPrefix = "progress_";
        public const string FailWhenPrefix = "fail_when_";
        public const string WatcherModesKey = "watcher_modes";
        public const string RepeatMode = "repeat";
        public const string OnceMode = "once";
        public const string FlowMode = "flow";

        // PORTED_RVA: 0x5f23f98
        public static readonly FlowPort BodyFlowPort = new FlowPort(BodyPort);
        public static readonly FlowPort GenerationFlowPort = new FlowPort(GenerationPort);
        public static readonly FlowPort OnExitFlowPort = new FlowPort(OnExitPort);
        public static readonly ProducerBranchPorts None = new ProducerBranchPorts(Array.Empty<ProducerBranchPort>());

        // PORTED_RVA: 0x5f21490
        public IReadOnlyList<ProducerBranchPort> All { get; }

        // PORTED_RVA: 0x5f21460
        private ProducerBranchPorts(IReadOnlyList<ProducerBranchPort> all)
        {
            All = all;
        }

        // PORTED_RVA: 0x5f21498
        public static ProducerBranchPorts ForVisit(IDictionary<string, object> descrNode, bool withGeneration)
        {
            List<ProducerBranchPort> list = new List<ProducerBranchPort>();
            if (withGeneration)
            {
                list.Add(new ProducerBranchPort(GenerationFlowPort, ProducerBranchKind.Generation, ProducerBranchMode.Once, "On Generation"));
            }

            list.Add(new ProducerBranchPort(BodyFlowPort, ProducerBranchKind.Body, ProducerBranchMode.Once, "Body"));
            IDictionary<string, object> modes = ReadModes(descrNode);
            foreach (FlowPort port in ParseFamily(descrNode, WatcherPrefix))
            {
                ProducerBranchMode mode = ModeOf(modes, port.Name);
                string label = Label("Watcher", port.Name, WatcherPrefix);
                list.Add(new ProducerBranchPort(port, ProducerBranchKind.Watcher, mode, label));
            }

            list.Add(new ProducerBranchPort(OnExitFlowPort, ProducerBranchKind.OnExit, ProducerBranchMode.Once, "On Exit"));
            return new ProducerBranchPorts(list);
        }

        // PORTED_RVA: 0x5f22370
        public static ProducerBranchPorts ForObjective(IDictionary<string, object> descrNode)
        {
            List<ProducerBranchPort> list = new List<ProducerBranchPort>();
            IDictionary<string, object> modes = ReadModes(descrNode);
            foreach (FlowPort port in ParseFamily(descrNode, ProgressPrefix))
            {
                ProducerBranchMode mode = modes != null && modes.GetString(port.Name, string.Empty) == OnceMode
                    ? ProducerBranchMode.Once
                    : ProducerBranchMode.Repeat;
                string label = Label("Progress", port.Name, ProgressPrefix);
                list.Add(new ProducerBranchPort(port, ProducerBranchKind.Watcher, mode, label));
            }

            foreach (FlowPort port in ParseFamily(descrNode, FailWhenPrefix))
            {
                string label = Label("Fail When", port.Name, FailWhenPrefix);
                list.Add(new ProducerBranchPort(port, ProducerBranchKind.Watcher, ProducerBranchMode.Once, label));
            }

            return new ProducerBranchPorts(list);
        }

        // PORTED_RVA: 0x5f22c84
        public static ProducerBranchPorts ForRoot(IProducerDescription description)
        {
            int? count = description?.Watchers?.Count;
            if (!count.HasValue || count.Value == 0)
            {
                return None;
            }

            ProducerBranchPort[] ports = new ProducerBranchPort[count.Value];
            for (int i = 0; i < count.Value; i++)
            {
                FlowPort port = RootWatcherPort(i);
                ProducerBranchMode mode = ModeOf(description.WatcherModes, port.Name);
                ports[i] = new ProducerBranchPort(port, ProducerBranchKind.Watcher, mode, string.Format("Watcher {0}", i + 1));
            }

            return new ProducerBranchPorts(ports);
        }

        // PORTED_RVA: 0x5f23020
        public static FlowPort RootWatcherPort(int slot)
        {
            return new FlowPort(WatcherPrefix + (slot + 1).ToString(CultureInfo.InvariantCulture));
        }

        // PORTED_RVA: 0x5f230d8
        public bool TryGet(FlowPort port, out ProducerBranchPort branch)
        {
            foreach (ProducerBranchPort item in All)
            {
                if (item.Port.Equals(port))
                {
                    branch = item;
                    return true;
                }
            }

            branch = default;
            return false;
        }

        // PORTED_RVA: 0x5f23434
        public bool Has(ProducerBranchKind kind)
        {
            foreach (ProducerBranchPort item in All)
            {
                if (item.Kind == kind)
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5f236f4
        public IReadOnlyList<ProducerFlowPortSpec> AddTo(IReadOnlyList<ProducerFlowPortSpec> staticSpecs)
        {
            List<ProducerFlowPortSpec> list = null;
            foreach (ProducerBranchPort branch in All)
            {
                if (branch.Kind != ProducerBranchKind.Watcher)
                {
                    continue;
                }

                if (list == null)
                {
                    list = new List<ProducerFlowPortSpec>(staticSpecs);
                }

                list.Add(new ProducerFlowPortSpec(branch.Port.Name, branch.Label, false));
            }

            return list ?? staticSpecs;
        }

        // PORTED_RVA: 0x5f21d2c
        public static IReadOnlyList<FlowPort> ParseFamily(IDictionary<string, object> descrNode, string prefix)
        {
            List<(int, string)> keys = new List<(int, string)>();
            if (descrNode != null && descrNode.TryGetValue("connections", out object raw))
            {
                IDictionary<string, object> connections = RawNode.ToObjectMap(raw);
                if (connections != null)
                {
                    foreach (string key in connections.Keys)
                    {
                        if (TryGetNumber(key, prefix, out int number))
                        {
                            keys.Add((number, key));
                        }
                    }
                }
            }

            return ToPorts(keys);
        }

        // PORTED_RVA: 0x5f23b10
        public static bool TryGetNumber(string key, string prefix, out int number)
        {
            number = 0;
            if (key == null || key.Length <= prefix.Length || !key.StartsWith(prefix, StringComparison.Ordinal))
            {
                return false;
            }

            for (int i = prefix.Length; i < key.Length; i++)
            {
                char c = key[i];
                if (c < '0' || c > '9')
                {
                    return false;
                }
            }

            return int.TryParse(key.Substring(prefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out number) && number > 0;
        }

        // PORTED_RVA: 0x5f23e9c
        public static bool IsNumberedWatcher(string key)
        {
            return TryGetNumber(key, WatcherPrefix, out _)
                || TryGetNumber(key, ProgressPrefix, out _)
                || TryGetNumber(key, FailWhenPrefix, out _);
        }

        // PORTED_RVA: 0x5f151b4
        public static bool IsBranchPort(string key)
        {
            if (key == BodyPort || key == GenerationPort || key == OnExitPort)
            {
                return true;
            }

            return IsNumberedWatcher(key);
        }

        // PORTED_RVA: 0x5f21c50
        public static IDictionary<string, object> ReadModes(IDictionary<string, object> descrNode)
        {
            if (descrNode != null && descrNode.TryGetValue(WatcherModesKey, out object raw))
            {
                return RawNode.ToObjectMap(raw);
            }

            return null;
        }

        // PORTED_RVA: 0x5f2222c
        private static ProducerBranchMode ModeOf(IDictionary<string, object> modes, string port)
        {
            string mode = modes != null ? modes.GetString(port, string.Empty) : null;
            if (mode == RepeatMode)
            {
                return ProducerBranchMode.Repeat;
            }

            if (mode == FlowMode)
            {
                return ProducerBranchMode.Flow;
            }

            return ProducerBranchMode.Once;
        }

        // PORTED_RVA: 0x5f222f4
        private static string Label(string family, string port, string prefix)
        {
            return family + " " + port.Substring(prefix.Length);
        }

        // PORTED_RVA: 0x5f23c5c
        private static IReadOnlyList<FlowPort> ToPorts(List<(int, string)> keys)
        {
            if (keys.Count == 0)
            {
                return Array.Empty<FlowPort>();
            }

            keys.Sort((left, right) => left.Item1.CompareTo(right.Item1));
            FlowPort[] ports = new FlowPort[keys.Count];
            for (int i = 0; i < keys.Count; i++)
            {
                ports[i] = new FlowPort(keys[i].Item2);
            }

            return ports;
        }
    }
}
