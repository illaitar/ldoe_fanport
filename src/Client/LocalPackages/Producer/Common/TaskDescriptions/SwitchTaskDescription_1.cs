// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.SwitchTaskDescription`1
using System;
using System.Collections.Generic;
using System.Globalization;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    public abstract class SwitchTaskDescription<T> : ProducerTaskDescription
    {
        [FlowOutput(null, false)]
        public const string DefaultPort = "default";

        // PORTED_RVA: 0x7b944bc
        public static readonly FlowPort DefaultFlowPort = new FlowPort(DefaultPort);

        [DynamicType]
        [FieldLabel(null)]
        public ProducerInput<T> value;

        [FieldExclude]
        public IList<T> cases;

        private FlowPort[] _casePorts;

        // PORTED_RVA: 0x7b932ec
        protected SwitchTaskDescription(
            IDictionary<string, object> descrNode,
            Func<IDictionary<string, object>, string, T> parseValue,
            Func<object, ValueTuple<bool, T>> parseCase) : base(descrNode)
        {
            value = ParsedInput(descrNode, "value", parseValue);
            cases = new List<T>();

            IList<object> rawCases = descrNode.GetObjectList("cases");
            for (int i = 0; i < rawCases.Count; i++)
            {
                ValueTuple<bool, T> parsed = parseCase(rawCases[i]);
                if (!parsed.Item1)
                {
                    AddParseDiagnostic(string.Format("cases[{0}]", i), "Кейс не является корректным значением " + typeof(T).Name);
                }
                else
                {
                    cases.Add(parsed.Item2);
                }
            }

            _casePorts = BuildCasePorts();
        }

        // PORTED_RVA: 0x7b936e4
        public FlowPort CaseFlowPort(int index)
        {
            if (_casePorts == null || _casePorts.Length != cases.Count)
            {
                _casePorts = BuildCasePorts();
            }

            return _casePorts[index];
        }

        // PORTED_RVA: 0x7b937f4
        private FlowPort[] BuildCasePorts()
        {
            FlowPort[] ports = new FlowPort[cases.Count];
            for (int i = 0; i < ports.Length; i++)
            {
                ports[i] = new FlowPort(FormatPortKey(cases[i]));
            }

            return ports;
        }

        // PORTED_RVA: 0x7b93a18
        public override void Validate(IProducerNodeValidationContext context)
        {
            HashSet<string> used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < cases.Count; i++)
            {
                string port = FormatPortKey(cases[i]);
                if (string.IsNullOrWhiteSpace(port))
                {
                    context.ErrorAt("switch-cases", string.Format("cases[{0}]", i), "Значение кейса должно давать непустое имя выходного порта");
                }
                else if (!used.Add(port))
                {
                    context.ErrorAt("switch-cases", string.Format("cases[{0}]", i), "Среди кейсов повторяется выходной порт '" + port + "'");
                }
            }
        }

        // PORTED_RVA: 0x7b93e60
        public override IReadOnlyList<ProducerFlowPortSpec> GetFlowOutputSpecs()
        {
            List<ProducerFlowPortSpec> list = new List<ProducerFlowPortSpec>();
            list.Add(new ProducerFlowPortSpec(DefaultPort, "Default", true));

            foreach (T item in cases)
            {
                string port = FormatPortKey(item);
                if (!string.IsNullOrWhiteSpace(port))
                {
                    list.Add(new ProducerFlowPortSpec(port, null, true));
                }
            }

            return list;
        }

        // PORTED_RVA: 0x7b9433c
        public static string FormatPortKey(T caseValue)
        {
            string text = caseValue is IConvertible convertible
                ? convertible.ToString(CultureInfo.InvariantCulture)
                : (caseValue?.ToString() ?? string.Empty);
            return text.ToLowerInvariant();
        }
    }
}
