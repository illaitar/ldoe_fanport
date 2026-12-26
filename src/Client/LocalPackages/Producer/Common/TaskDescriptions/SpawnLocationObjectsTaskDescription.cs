// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.SpawnLocationObjectsTaskDescription
using System;
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeDisplay("Spawn Location Objects", "Спавнит объекты локации, каждая запись настраивается отдельно", 0.5f, 0.7f, 0.4f, true, true, 1)]
    [ProducerType(typeof(IProducerTaskDescription), "spawn_location_objects")]
    public class SpawnLocationObjectsTaskDescription : ProducerTaskDescription, IProducerReferencingNode
    {
        // PORTED_RVA: 0x462133c
        [FieldExclude]
        public List<LocationObjectSpawnEntryData> Entries { get; }

        // PORTED_RVA: 0x4621344
        [FieldLabel("Cleanup On End")]
        public bool CleanupOnEnd { get; }

        // PORTED_RVA: 0x462134c
        [FieldLabel("Cleanup On Leave")]
        public bool CleanupOnLeave { get; }

        // PORTED_RVA: 0x4621354
        // PORTED_RVA: 0x4621f68
        [FieldExclude]
        public IEnumerable<string> ReferencedProducerIds
        {
            get
            {
                foreach (LocationObjectSpawnEntryData entry in Entries)
                {
                    yield return entry.ProducerId;
                }
            }
        }

        // PORTED_RVA: 0x4621408
        public SpawnLocationObjectsTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            CleanupOnEnd = ParseBoolField(descrNode, "cleanup_on_end", false);
            CleanupOnLeave = ParseBoolField(descrNode, "cleanup_on_leave", false);
            Entries = new List<LocationObjectSpawnEntryData>();

            IList<object> rawEntries = descrNode.GetObjectList("entries");
            for (int i = 0; i < rawEntries.Count; i++)
            {
                if (!(rawEntries[i] is IDictionary<string, object> dict))
                {
                    AddParseDiagnostic(string.Format("entries[{0}]", i), "Запись объекта локации должна быть объектом");
                }
                else
                {
                    try
                    {
                        Entries.Add(new LocationObjectSpawnEntryData(dict));
                    }
                    catch (Exception ex)
                    {
                        AddParseDiagnostic(string.Format("entries[{0}]", i), "Некорректная запись объекта локации: " + ex.Message);
                    }
                }
            }
        }

        // PORTED_RVA: 0x46218f4
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (context.HasAnyInputBindingUnder("entries"))
            {
                return;
            }

            if (Entries == null || Entries.Count == 0)
            {
                context.WarningAt("location-object-entries", "entries", "У Spawn Location Objects нет записей, он ничего не заспавнит");
                return;
            }

            for (int i = 0; i < Entries.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(Entries[i].LocationObjectId))
                {
                    context.WarningAt("location-object-id", string.Format("entries[{0}].location_object_id", i), string.Format("В записи {0} не задан Location Object Id, она будет пропущена", i + 1));
                }

                if (string.IsNullOrWhiteSpace(Entries[i].ProducerId))
                {
                    continue;
                }

                if (!context.TryGetProducer(Entries[i].ProducerId, out IProducerDescription owner))
                {
                    context.ErrorAt("owner-producer", string.Format("entries[{0}].producer_id", i), string.Format("Продюсера-владельца '{0}' из записи {1} не существует", Entries[i].ProducerId, i + 1));
                }
                else if (ProducerGraphKinds.IsQuest(owner))
                {
                    context.ErrorAt("owner-producer", string.Format("entries[{0}].producer_id", i), "'" + Entries[i].ProducerId + "' - граф квеста: продюсером-владельцем он быть не может");
                }
                else
                {
                    ProducerReferenceCycle.Report(context, Entries[i].ProducerId, string.Format("entries[{0}].producer_id", i), string.Format("Владелец записи {0} в Spawn Location Objects", i + 1));
                }
            }
        }
    }
}
