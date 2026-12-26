// PORTED_CLASS: LocalPackages.Producer.Common.Descriptions.ProducerPersistenceDescription
using System;
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.Descriptions
{
    public sealed class ProducerPersistenceDescription
    {
        // PORTED_RVA: 0x44d08e8
        public string Scope { get; }

        // PORTED_RVA: 0x44d08f0
        public ProducerPersistenceDescription(IDictionary<string, object> node)
        {
            Scope = node.GetString("scope", string.Empty);
            if (Scope != "location" && Scope != "player")
            {
                throw new InvalidOperationException("Producer persistence scope must be location or player");
            }
        }

        // PORTED_RVA: 0x44d0a20
        public static string FindIncompatibility(IProducerDescription description, ProducerCheckpointRecord record)
        {
            if (!GetResumeEntries(description).ContainsKey(record.Checkpoint))
            {
                return "checkpoint '" + record.Checkpoint + "' does not exist in the producer graph";
            }

            return ProducerBlackboardSnapshot.FindIncompatibility(description, record.Blackboard);
        }

        // PORTED_RVA: 0x44d12f8
        private static bool IsStaticQuestTarget(RunProducerTaskDescription run, Func<string, bool> isQuestGraph)
        {
            if (isQuestGraph == null)
            {
                return false;
            }

            foreach (ProducerInputBinding binding in run.GetActiveInputBindings())
            {
                if (binding.Target.Root == "producer_id")
                {
                    return false;
                }
            }

            return isQuestGraph(run.ProducerId.FallbackValue);
        }

        // PORTED_RVA: 0x44d163c
        public static string GetUnsupportedNodeReason(IProducerTaskDescription task, string scope, Func<string, bool> isQuestGraph = default)
        {
            if (task == null)
            {
                return null;
            }

            if (task is RunProducerTaskDescription runProducer)
            {
                return IsStaticQuestTarget(runProducer, isQuestGraph)
                    ? null
                    : "Run Producer внутри сохраняемого сценария работает только с графом квеста: дочернему продюсеру нужна согласованная политика восстановления, а квест восстанавливает журнал.";
            }

            if (task is SpawnLocationObjectsTaskDescription || task is ObjectTaskDescription || task is GenerateLocationTaskDescription)
            {
                return "Этот спавнер пока не поддерживает восстановление объектов из контрольной точки. Для него нужна отдельная политика сохранения и восстановления.";
            }

            if (task is RunSpawnerTaskDescription runSpawner)
            {
                return !runSpawner.Serialized
                    ? "Run Spawner с сохранением прогресса требует Serialized: иначе после перезагрузки нода запросит спавнер снова, и его персонажи появятся второй раз."
                    : null;
            }

            if (task is SpawnAvatarTaskDescription spawnAvatar)
            {
                if (scope != "location")
                {
                    return "Spawn Avatar с сохранением прогресса поддерживается только в scope location.";
                }

                if (!spawnAvatar.CleanupOnEnd)
                {
                    return "Spawn Avatar с сохранением прогресса требует Cleanup On End, чтобы повторный вход не создавал дубликаты.";
                }

                if (spawnAvatar.SpawnAsDog)
                {
                    return "Spawn As Dog пока не поддерживает восстановление из контрольной точки.";
                }

                if (!string.IsNullOrEmpty(spawnAvatar.ProducerId))
                {
                    return "Owner Producer у Spawn Avatar внутри сохраняемого сценария пока не поддерживается.";
                }

                foreach (ProducerInputBinding binding in spawnAvatar.GetActiveInputBindings())
                {
                    if (binding.Target.Root == "producer_id")
                    {
                        return "Привязка Owner Producer у Spawn Avatar внутри сохраняемого сценария пока не поддерживается.";
                    }
                }

                return null;
            }

            if (task is WaveTaskDescription wave)
            {
                if (scope != "location")
                {
                    return "Wave с сохранением прогресса поддерживается только в scope location.";
                }

                if (!wave.CleanupOnEnd)
                {
                    return "Wave с сохранением прогресса требует Cleanup On End, чтобы повторный вход не создавал дубликаты.";
                }

                foreach (WaveSpawnEntry entry in wave.Spawns)
                {
                    if (!string.IsNullOrEmpty(entry.ProducerId))
                    {
                        return "Owner Producer у записей Wave внутри сохраняемого сценария пока не поддерживается.";
                    }
                }

                foreach (ProducerInputBinding binding in wave.GetActiveInputBindings())
                {
                    if (binding.Target.Root == "cleanup_on_end")
                    {
                        return "Wave с сохранением прогресса требует постоянный Cleanup On End без входящей привязки.";
                    }

                    if (binding.Target.Root == "spawns")
                    {
                        ProducerInputTargetSegment[] segments = binding.Target.Segments;
                        if (segments.Length < 2 || segments[1].Key == "producer_id")
                        {
                            return "Привязка массива Spawns, целой записи или Owner Producer у Wave может создать вложенный запуск; в сохраняемом сценарии она пока не поддерживается.";
                        }
                    }
                }
            }

            return null;
        }

        // PORTED_RVA: 0x44d0ae4
        public static Dictionary<string, string> GetResumeEntries(IProducerDescription description)
        {
            Dictionary<string, string> entries = new Dictionary<string, string>(StringComparer.Ordinal);
            if (description.Tasks == null)
            {
                return entries;
            }

            foreach (IProducerTaskDescription task in description.Tasks)
            {
                if (!(task is CheckpointTaskDescription checkpoint))
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(checkpoint.CheckpointId) || entries.ContainsKey(checkpoint.CheckpointId))
                {
                    throw new InvalidOperationException("Checkpoint IDs must be nonempty and unique within a producer");
                }

                if (description.Connections != null
                    && description.Connections.TryGetValue(checkpoint.Id, out IDictionary<string, string> nodeConnections)
                    && nodeConnections != null
                    && nodeConnections.TryGetValue("resume", out string resumeTarget)
                    && !string.IsNullOrWhiteSpace(resumeTarget))
                {
                    entries.Add(checkpoint.CheckpointId, resumeTarget);
                }
                else
                {
                    throw new InvalidOperationException("Checkpoint '" + checkpoint.CheckpointId + "' requires a Restored connection");
                }
            }

            return entries;
        }
    }
}
