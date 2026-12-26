// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.SpawnDecorObjectsTaskDescription
using System;
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeDisplay("Spawn Decor Objects", "Ставит декор локации, каждая запись настраивается отдельно", 0.45f, 0.6f, 0.35f, true, true, 1)]
    [ProducerType(typeof(IProducerTaskDescription), "spawn_decor_objects")]
    public class SpawnDecorObjectsTaskDescription : ProducerTaskDescription
    {
        // PORTED_RVA: 0x462073c
        [FieldExclude]
        public List<DecorObjectSpawnEntryData> Entries { get; }

        // PORTED_RVA: 0x4620744
        [FieldLabel("Cleanup On End")]
        public bool CleanupOnEnd { get; }

        // PORTED_RVA: 0x462074c
        [FieldLabel("Cleanup On Leave")]
        public bool CleanupOnLeave { get; }

        // PORTED_RVA: 0x4620754
        public SpawnDecorObjectsTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            CleanupOnEnd = ParseBoolField(descrNode, "cleanup_on_end", false);
            CleanupOnLeave = ParseBoolField(descrNode, "cleanup_on_leave", false);
            Entries = new List<DecorObjectSpawnEntryData>();

            IList<object> rawEntries = descrNode.GetObjectList("entries");
            for (int i = 0; i < rawEntries.Count; i++)
            {
                if (!(rawEntries[i] is IDictionary<string, object> dict))
                {
                    AddParseDiagnostic(string.Format("entries[{0}]", i), "Запись декора должна быть объектом");
                }
                else
                {
                    try
                    {
                        Entries.Add(new DecorObjectSpawnEntryData(dict));
                    }
                    catch (Exception ex)
                    {
                        AddParseDiagnostic(string.Format("entries[{0}]", i), "Некорректная запись декора: " + ex.Message);
                    }
                }
            }
        }

        // PORTED_RVA: 0x4620c40
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (context.HasAnyInputBindingUnder("entries"))
            {
                return;
            }

            if (Entries == null || Entries.Count == 0)
            {
                context.WarningAt("decor-object-entries", "entries", "У Spawn Decor Objects нет записей, он ничего не поставит");
                return;
            }

            for (int i = 0; i < Entries.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(Entries[i].DecorObjectId))
                {
                    context.WarningAt("decor-object-id", string.Format("entries[{0}].decor_object_id", i), string.Format("В записи {0} не задан Decor Object Id, она будет пропущена", i + 1));
                }
            }
        }
    }
}
