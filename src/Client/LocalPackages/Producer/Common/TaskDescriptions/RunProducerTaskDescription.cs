// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.RunProducerTaskDescription
using System.Collections.Generic;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [ProducerType(typeof(IProducerTaskDescription), "run_producer")]
    public class RunProducerTaskDescription : ProducerTaskDescription, IProducerReferencingNode
    {
        public const string CompletedPort = "completed";
        public const string StoppedPort = "stopped";

        // PORTED_RVA: 0x461ba2c
        public static readonly FlowPort CompletedFlowPort = new FlowPort(CompletedPort);
        public static readonly FlowPort StoppedFlowPort = new FlowPort(StoppedPort);

        // PORTED_RVA: 0x4619c3c
        [ContentDropdown("producers", PreferredKind = "producer")]
        [FieldLabel(null)]
        public ProducerInput<string> ProducerId { get; }

        // PORTED_RVA: 0x4619c48
        [FieldLabel(null)]
        public bool WaitForCompletion { get; }

        // PORTED_RVA: 0x4619c50
        [FieldLabel(null)]
        public bool ShareBlackboard { get; }

        // PORTED_RVA: 0x4619c58
        [FieldExclude]
        [ValueOutput("Result")]
        public object Result => null;

        // PORTED_RVA: 0x4619c60
        [FieldExclude]
        public IReadOnlyDictionary<string, object> Overrides { get; }

        // PORTED_RVA: 0x4619c68
        // PORTED_RVA: 0x461bb0c
        [FieldExclude]
        public IEnumerable<string> ReferencedProducerIds
        {
            get
            {
                string id = ProducerId.FallbackValue;
                if (!string.IsNullOrWhiteSpace(id))
                {
                    yield return id;
                }
            }
        }

        // PORTED_RVA: 0x4619d1c
        public RunProducerTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            ProducerId = StringInput(descrNode, "producer_id", string.Empty);
            Overrides = ProducerOverridesParser.Parse(descrNode);
            WaitForCompletion = ParseBoolField(descrNode, "wait_for_completion", true);
            ShareBlackboard = ParseBoolField(descrNode, "share_blackboard", false);
        }

        // PORTED_RVA: 0x4619e68
        private void ValidateQuestTarget(IProducerNodeValidationContext context, string producerId)
        {
            if (ProducerGraphKinds.IsQuest(context.Producer))
            {
                context.ErrorAt("run-producer-quest", "producer_id", "'" + producerId + "' - граф квеста: из графа квеста другой квест выдаёт награда start_quest_new");
            }

            if (ShareBlackboard)
            {
                context.ErrorAt("run-producer-quest", "share_blackboard", "У квеста свой блекборд, он хранится в самом квесте: Share Blackboard с квестом не работает");
            }

            if (Overrides != null && Overrides.Count > 0)
            {
                context.ErrorAt("run-producer-quest", "overrides", "Квест выдаёт журнал, переопределения блекборда ему не передаются");
            }
        }

        // PORTED_RVA: 0x461a1d0
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (context.HasAnyInputBindingUnder("producer_id"))
            {
                return;
            }

            string producerId = ProducerId.FallbackValue;
            if (string.IsNullOrWhiteSpace(producerId))
            {
                context.ErrorAt("child-references", "producer_id", "producer_id не может быть пустым");
                return;
            }

            if (!context.TryGetProducer(producerId, out IProducerDescription target))
            {
                context.ErrorAt("child-references", "producer_id", "Продюсера '" + producerId + "' не существует");
                return;
            }

            ProducerReferenceCycle.Report(context, producerId, "producer_id", "Цель Run Producer");
            if (ProducerGraphKinds.IsQuest(target))
            {
                ValidateQuestTarget(context, producerId);
                return;
            }

            HashSet<string> sharedKeys = ShareBlackboard ? ValidateSharedBlackboard(context, target) : null;
            if (Overrides == null || Overrides.Count == 0)
            {
                return;
            }

            foreach (KeyValuePair<string, object> kvp in Overrides)
            {
                if (target.Blackboard == null || !target.Blackboard.TryGetValue(kvp.Key, out object declared))
                {
                    context.ErrorAt("child-references", "overrides." + kvp.Key, string.Format("Ключ переопределения '{0}' не объявлен в продюсере '{1}'", kvp.Key, ProducerId));
                    continue;
                }

                if (sharedKeys != null && sharedKeys.Contains(kvp.Key))
                {
                    context.ErrorAt("child-references", "overrides." + kvp.Key, "Ключ '" + kvp.Key + "' общий с родителем через Share Blackboard, переопределять его нельзя");
                    continue;
                }

                if (kvp.Value == null)
                {
                    context.ErrorAt("child-references", "overrides." + kvp.Key, "У ключа переопределения '" + kvp.Key + "' значение null");
                    continue;
                }

                if (declared == null)
                {
                    context.ErrorAt("child-references", "overrides." + kvp.Key, "У ключа переопределения '" + kvp.Key + "' нет пригодного объявленного типа");
                    continue;
                }

                if (!BlackboardConversion.TryConvert(kvp.Value, declared.GetType(), out _))
                {
                    context.ErrorAt("child-references", "overrides." + kvp.Key, "У ключа переопределения '" + kvp.Key + "' значение типа " + kvp.Value.GetType().Name + " не совпадает с объявленным типом " + declared.GetType().Name);
                }
            }
        }

        // PORTED_RVA: 0x461ae2c
        private static HashSet<string> ValidateSharedBlackboard(IProducerNodeValidationContext context, IProducerDescription target)
        {
            HashSet<string> shared = new HashSet<string>();
            if (target is IProducerPersistenceDescription persistenceTarget && persistenceTarget.Persistence != null)
            {
                context.ErrorAt("run-producer-share", "share_blackboard", "Продюсер '" + target.Id + "' сохраняет прогресс, делить с ним blackboard нельзя");
            }

            IDictionary<string, object> parentBlackboard = context.Producer?.Blackboard;
            if (parentBlackboard != null && target.Blackboard != null)
            {
                foreach (KeyValuePair<string, object> kvp in target.Blackboard)
                {
                    if (!parentBlackboard.TryGetValue(kvp.Key, out object parentVal))
                    {
                        continue;
                    }

                    if (parentVal != null && kvp.Value != null && parentVal.GetType() == kvp.Value.GetType())
                    {
                        shared.Add(kvp.Key);
                    }
                    else
                    {
                        context.WarningAt("run-producer-share", "share_blackboard", "Ключ '" + kvp.Key + "' есть у обоих продюсеров, но с разными типами — он останется у каждого свой");
                    }
                }
            }

            if (shared.Count == 0)
            {
                context.WarningAt("run-producer-share", "share_blackboard", "У продюсера '" + target.Id + "' нет ключей blackboard с тем же именем и типом, делить нечего");
            }

            return shared;
        }

        // PORTED_RVA: 0x461b810
        public override IReadOnlyList<ProducerFlowPortSpec> GetFlowOutputSpecs()
        {
            return GetFlowOutputSpecs(WaitForCompletion);
        }

        // PORTED_RVA: 0x461b86c
        public static IReadOnlyList<ProducerFlowPortSpec> GetFlowOutputSpecs(bool waitForCompletion)
        {
            if (waitForCompletion)
            {
                return new ProducerFlowPortSpec[]
                {
                    new ProducerFlowPortSpec(CompletedPort, "Completed", true),
                    new ProducerFlowPortSpec(StoppedPort, "Stopped", true)
                };
            }

            return new ProducerFlowPortSpec[]
            {
                new ProducerFlowPortSpec("out", "Out", true)
            };
        }
    }
}
