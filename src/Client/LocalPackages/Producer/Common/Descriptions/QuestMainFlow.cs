// PORTED_CLASS: LocalPackages.Producer.Common.Descriptions.QuestMainFlow
using System;
using System.Collections.Generic;

namespace LocalPackages.Producer.Common.Descriptions
{
    public static class QuestMainFlow
    {
        // PORTED_RVA: 0x44d7da0
        private static readonly HashSet<string> SkeletonTypes = new HashSet<string>(StringComparer.Ordinal)
        {
            "objective",
            "location_setup",
            "goto",
            "parallel",
            "loop",
            "await",
            "reroute",
            "log",
            "finish",
            "end"
        };

        // PORTED_RVA: 0x44d7c9c
        public static bool IsSkeleton(IProducerTaskDescription task)
        {
            return task != null && SkeletonTypes.Contains(task.Type);
        }
    }
}
