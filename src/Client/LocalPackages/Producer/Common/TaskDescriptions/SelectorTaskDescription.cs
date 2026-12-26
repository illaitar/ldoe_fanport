// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.SelectorTaskDescription
using System;
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [GraphKinds(ProducerGraphKind.Behavior)]
    [ProducerType(typeof(IProducerTaskDescription), "selector")]
    public class SelectorTaskDescription : ProducerTaskDescription
    {
        public const string CasesKey = "cases";

        [FlowOutput("Default", false)]
        public const string DefaultPort = "default";

        // PORTED_RVA: 0x461dcf0
        public static readonly FlowPort DefaultFlowPort = new FlowPort(DefaultPort);

        [FieldExclude]
        public IReadOnlyList<SelectorCase> cases;

        // PORTED_RVA: 0x461c630
        public SelectorTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            List<SelectorCase> list = new List<SelectorCase>();
            IList<object> rawCases = descrNode.GetObjectList(CasesKey);
            int index = 0;
            foreach (object item in rawCases)
            {
                if (!(item is IDictionary<string, object> dict))
                {
                    AddParseDiagnostic(string.Format("{0}[{1}]", CasesKey, index), "Кейс If Else (Selector) должен быть объектом с полями port, key и value");
                }
                else
                {
                    SelectorCase selectorCase = new SelectorCase(dict);
                    list.Add(selectorCase);
                    if (!selectorCase.HasKnownOperator)
                    {
                        AddParseDiagnostic(string.Format("{0}[{1}].{2}", CasesKey, index, SelectorCase.OperatorKey), "Неизвестный оператор кейса If Else (Selector): '" + selectorCase.OperatorToken + "'");
                    }
                }

                index++;
            }

            cases = list;
        }

        // PORTED_RVA: 0x461cbe8
        public override IReadOnlyList<ProducerFlowPortSpec> GetFlowOutputSpecs()
        {
            List<ProducerFlowPortSpec> specs = new List<ProducerFlowPortSpec>();
            foreach (SelectorCase c in cases)
            {
                if (!string.IsNullOrWhiteSpace(c.Port))
                {
                    specs.Add(new ProducerFlowPortSpec(c.Port, c.Port, true));
                }
            }

            specs.Add(new ProducerFlowPortSpec(DefaultPort, "Default", true));
            return specs;
        }

        // PORTED_RVA: 0x461d078
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (cases.Count == 0)
            {
                context.WarningAt("selector-cases", CasesKey, "У If Else (Selector) нет ни одного кейса: он всегда уходит в Default");
            }

            HashSet<string> usedPorts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            usedPorts.Add(DefaultPort);

            for (int i = 0; i < cases.Count; i++)
            {
                SelectorCase c = cases[i];
                string path = string.Format("{0}[{1}]", CasesKey, i);

                if (string.IsNullOrWhiteSpace(c.Port))
                {
                    context.ErrorAt("selector-case-port", path, "Кейсу If Else (Selector) нужно имя выхода");
                }
                else if (!usedPorts.Add(c.Port))
                {
                    context.ErrorAt("selector-case-port", path, "Выход '" + c.Port + "' у If Else (Selector) повторяется: у каждого кейса своё имя, а default занят под Default");
                }

                if (string.IsNullOrWhiteSpace(c.Key))
                {
                    context.ErrorAt("selector-case-key", path, "Кейсу '" + c.Port + "' нужен ключ blackboard, который он проверяет");
                    continue;
                }

                IDictionary<string, object> blackboard = context.Producer?.Blackboard;
                if (blackboard == null || !blackboard.TryGetValue(c.Key, out object declared))
                {
                    context.ErrorAt("selector-case-key", path, "Ключ '" + c.Key + "' из кейса '" + c.Port + "' не объявлен на blackboard: его значение некому проверить");
                    continue;
                }

                if (!SelectorCase.IsSupportedType(declared))
                {
                    context.ErrorAt("selector-case-key", path, "If Else (Selector) сравнивает только bool, int, float и string, а ключ '" + c.Key + "' другого типа");
                    continue;
                }

                if (!c.FitsType(declared))
                {
                    context.ErrorAt("selector-case-value", path, "Значение кейса '" + c.Port + "' не подходит к типу ключа '" + c.Key + "'");
                }

                if (!SelectorCase.SupportsOperator(declared, c.Operator))
                {
                    context.ErrorAt("selector-case-operator", path + ".operator", "Оператор кейса '" + c.Port + "' не подходит к ключу '" + c.Key + "': порядок сравнивается только у int и float, а exists у If Else (Selector) нет");
                }
            }
        }
    }
}
