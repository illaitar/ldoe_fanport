// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.LogTaskDescription
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeDisplay("Log", "Пишет сообщение в консоль", 0.5f, 0.5f, 0.5f, true, true, 1)]
    [ProducerType(typeof(IProducerTaskDescription), "log")]
    public class LogTaskDescription : ProducerTaskDescription
    {
        [FieldLabel("Type")]
        public LogType logType;

        [FieldLabel("Output")]
        public LogOutputChannel Output;

        [FieldLabel("Include In Build")]
        public bool IncludeInBuild;

        [FieldExclude]
        public string message;

        [FieldExclude]
        public List<string> args;

        // PORTED_RVA: 0x44e5e64
        [FieldExclude]
        public ProducerInput<object> MessageInput { get; }

        // PORTED_RVA: 0x44e5e70
        [FieldExclude]
        public List<ProducerInput<object>> ArgInputs { get; }

        // PORTED_RVA: 0x44e5e78
        public LogTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            logType = ParseEnumField(descrNode, "log_type", "log", LogType.Log);
            Output = ResolveOutput(descrNode);
            IncludeInBuild = ParseBoolField(descrNode, "include_in_build", false);
            message = descrNode.GetString("message", string.Empty);
            MessageInput = Input<object>("message", message);
            args = new List<string>();
            ArgInputs = new List<ProducerInput<object>>();

            IList<object> rawArgs = descrNode.GetObjectList("args");
            if (rawArgs == null)
            {
                return;
            }

            foreach (object rawArg in rawArgs)
            {
                string argText = rawArg?.ToString() ?? string.Empty;
                args.Add(argText);
                ArgInputs.Add(Input<object>(string.Format("arg_{0}", ArgInputs.Count), argText));
            }
        }

        // PORTED_RVA: 0x44e6660
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (!context.HasRootInputBinding("message") && string.IsNullOrWhiteSpace(message))
            {
                context.WarningAt("log-message", "message", "Сообщение пустое");
            }
        }

        // PORTED_RVA: 0x44e6514
        private LogOutputChannel ResolveOutput(IDictionary<string, object> descrNode)
        {
            if (descrNode.ContainsKey("output"))
            {
                return ParseEnumField(descrNode, "output", "options", LogOutputChannel.Options);
            }

            return ParseBoolField(descrNode, "use_unity_debug", false)
                ? LogOutputChannel.Debug
                : LogOutputChannel.Options;
        }
    }
}
