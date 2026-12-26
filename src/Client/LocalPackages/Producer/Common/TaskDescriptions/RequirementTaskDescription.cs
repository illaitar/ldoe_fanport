// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.RequirementTaskDescription
using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [ProducerType(typeof(IProducerTaskDescription), "requirement")]
    public class RequirementTaskDescription : ProducerTaskDescription
    {
        [FlowOutput("Pass", false)]
        public const string PassPort = "pass";

        [FlowOutput("Fail", false)]
        public const string FailPort = "fail";

        // PORTED_RVA: 0x4617cfc
        public static readonly FlowPort PassFlowPort = new FlowPort("pass");
        public static readonly FlowPort FailFlowPort = new FlowPort("fail");

        // PORTED_RVA: 0x4616d80
        [FieldLabel(null)]
        public RequirementTarget Target { get; }

        // PORTED_RVA: 0x4616d88
        [FieldLabel(null)]
        public RequirementMode Mode { get; }

        // PORTED_RVA: 0x4616d90
        [FieldLabel("Tracking Key")]
        [ShowWhen("Target", "tracked")]
        [TrackingKey]
        public ProducerInput<string> TrackingKey { get; }

        // PORTED_RVA: 0x4616d9c
        [FieldLabel("Match Mode")]
        [ShowWhen("Target", "tracked")]
        public RequirementMatchMode MatchMode { get; }

        // PORTED_RVA: 0x4616da4
        [FieldExclude]
        public IList<object> RequirementsRaw { get; }

        // PORTED_RVA: 0x4616dac
        public IList<IRequirement> Requirements { get; }

        // PORTED_RVA: 0x4617cec
        [FieldExclude]
        public override bool IsPulseDecision => Mode == RequirementMode.Check;

        // PORTED_RVA: 0x4616db4
        public RequirementTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Target = ParseEnumField(descrNode, "target", "player", RequirementTarget.Player);
            Mode = ParseEnumField(descrNode, "mode", "check", RequirementMode.Check);
            TrackingKey = StringInput(descrNode, "tracking_key", string.Empty);
            MatchMode = ParseEnumField(descrNode, "match_mode", "first", RequirementMatchMode.First);
            RequirementsRaw = descrNode.GetObjectList("requirements");
            Requirements = BuildRequirements(RequirementsRaw, AddParseDiagnostic);
        }

        // PORTED_RVA: 0x4617840
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (Target == RequirementTarget.Tracked)
            {
                ProducerTrackingKeys.ValidateRead(context, "tracking_key", TrackingKey.FallbackValue, true);
                if (string.IsNullOrWhiteSpace(TrackingKey.FallbackValue) && !context.HasRootInputBinding("tracking_key"))
                {
                    context.ErrorAt("requirement-tracking-key", "tracking_key", "Requirement по отслеживаемым сущностям нужен Tracking Key");
                }
            }
        }

        // PORTED_RVA: 0x4617a20
        public override IReadOnlyList<ProducerFlowPortSpec> GetFlowOutputSpecs()
        {
            return GetFlowOutputSpecs(Mode);
        }

        // PORTED_RVA: 0x4617cd4
        public override bool TryGetIsInstantForValidation(out bool isInstant)
        {
            isInstant = Mode == RequirementMode.Check;
            return true;
        }

        // PORTED_RVA: 0x4617a78
        public static IReadOnlyList<ProducerFlowPortSpec> GetFlowOutputSpecs(RequirementMode mode)
        {
            if (mode == RequirementMode.Watch)
            {
                return new[]
                {
                    new ProducerFlowPortSpec("pass", "Pass", false),
                    new ProducerFlowPortSpec("fail", "Fail", false),
                };
            }

            if (mode == RequirementMode.Wait)
            {
                return new[]
                {
                    new ProducerFlowPortSpec("out", "Out", true),
                };
            }

            return new[]
            {
                new ProducerFlowPortSpec("pass", "Pass", true),
                new ProducerFlowPortSpec("fail", "Fail", true),
            };
        }

        // PORTED_RVA: 0x4617064
        public static IList<IRequirement> BuildRequirements(object requirementsRaw, Action<string, string> reportDiagnostic = default)
        {
            List<IRequirement> result = new List<IRequirement>();
            if (!(requirementsRaw is IEnumerable enumerable) || requirementsRaw is string)
            {
                return result;
            }

            int index = 0;
            foreach (object item in enumerable)
            {
                if (!(item is IDictionary<string, object> dict))
                {
                    reportDiagnostic?.Invoke(string.Format("requirements[{0}]", index), "Запись требования должна быть объектом");
                }
                else
                {
                    string type = dict.GetString("type", string.Empty);
                    if (string.IsNullOrWhiteSpace(type))
                    {
                        reportDiagnostic?.Invoke(string.Format("requirements[{0}].type", index), "У требования обязателен тип");
                    }
                    else
                    {
                        try
                        {
                            IRequirement built = FactoryManager.Factory.Build<IRequirement>(type, dict);
                            if (built == null)
                            {
                                reportDiagnostic?.Invoke(string.Format("requirements[{0}]", index), "Неизвестный тип требования '" + type + "'");
                            }
                            else
                            {
                                result.Add(built);
                            }
                        }
                        catch (Exception ex)
                        {
                            reportDiagnostic?.Invoke(string.Format("requirements[{0}]", index), "Не удалось собрать требование '" + type + "': " + ex.Message);
                        }
                    }
                }

                index++;
            }

            return result;
        }
    }
}
