// PORTED_CLASS: LocalPackages.Producer.Tasks.ProducerLogOutput
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using UnityEngine;
using ProducerLogType = LocalPackages.Producer.Common.TaskDescriptions.LogType;

namespace LocalPackages.Producer.Tasks
{
    public static class ProducerLogOutput
    {
        // PORTED_RVA: 0x479c250
        public static void Write(ProducerLogType type, LogOutputChannel output, string message)
        {
            if (output != LogOutputChannel.Debug)
            {
                return;
            }

            switch (type)
            {
                case ProducerLogType.Warning:
                    Debug.LogWarning(message);
                    break;
                case ProducerLogType.Error:
                    Debug.LogError(message);
                    break;
                default:
                    Debug.Log(message);
                    break;
            }
        }
    }
}
