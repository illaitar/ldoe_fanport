// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.GroupClearedWatcherTaskDescription
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [HoldsProducer]
    [NodeDisplay("Wait For Group Cleared", "Вотчер: когда потоку больше нечего делать, держит продюсер, пока группа спавна не опустеет", 0.13f, 0.58f, 0.52f, true, true, 2)]
    [ProducerType(typeof(IProducerTaskDescription), "group_cleared_watcher")]
    [WatcherNode("он ждёт, когда потоку станет нечего делать, поэтому не может стоять на ветке этого же потока")]
    public class GroupClearedWatcherTaskDescription : ProducerTaskDescription
    {
        [FlowOutput("Cleared", false)]
        public const string ClearedPort = "cleared";

        // PORTED_RVA: 0x44e5744
        public static readonly FlowPort ClearedFlowPort = new FlowPort("cleared");

        // PORTED_RVA: 0x44e5654
        [FieldLabel("Watch All Spawns")]
        public bool WatchAll { get; }

        // PORTED_RVA: 0x44e565c
        [FieldLabel("Spawn Group")]
        [HideWhen("WatchAll", true)]
        public string Group { get; }

        // PORTED_RVA: 0x44e5664
        public GroupClearedWatcherTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            WatchAll = ParseBoolField(descrNode, "watch_all", false);
            Group = descrNode.GetString("group", string.Empty);
        }
    }
}
