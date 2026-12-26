// PORTED_CLASS: LocalPackages.Producer.Tasks.LogTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class LogTask : ProducerTask<LogTaskDescription>
    {
        // PORTED_RVA: 0x479bdf0
        public override bool IsInstant => true;

        // PORTED_RVA: 0x479bd90
        public LogTask(LogTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x479bdf8
        protected override void OnStart()
        {
            if (!Description.IncludeInBuild && !LogBuildContext.IsDebugBuild())
            {
                Complete();
                return;
            }

            string message = Description.MessageInput.Read(Values)?.ToString() ?? string.Empty;
            if (Description.args != null && Description.args.Count > 0)
            {
                for (int i = 0; i < Description.args.Count; i++)
                {
                    string placeholder = string.Format("{{{0}}}", i);
                    string replacement = ReadArg(i)?.ToString() ?? string.Empty;
                    message = message.Replace(placeholder, replacement);
                }
            }

            string formatted = string.Format("[Producer] {0} '{1}': {2}", Description.logType, Description.Id, message);
            ProducerLogOutput.Write(Description.logType, Description.Output, formatted);
            Complete();
        }

        // PORTED_RVA: 0x479c108
        private object ReadArg(int index)
        {
            if (index < Description.ArgInputs.Count)
            {
                return Description.ArgInputs[index].Read(Values);
            }

            return Description.args[index] ?? string.Empty;
        }
    }
}
