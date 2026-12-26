// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.AvatarStateEntry
using System;
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Attributes;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    public sealed class AvatarStateEntry
    {
        public const string JsonKey = "states";

        // PORTED_RVA: 0x44e003c
        [FieldLabel(null)]
        public string State { get; }

        // PORTED_RVA: 0x44e0044
        [FieldLabel(null)]
        public bool Enabled { get; }

        // PORTED_RVA: 0x44e004c
        public AvatarStateEntry(IDictionary<string, object> data)
        {
            State = data.GetString("state", string.Empty);
            Enabled = data.GetBool("enabled", true);
        }

        // PORTED_RVA: 0x44e0114
        public static List<AvatarStateEntry> ParseList(IDictionary<string, object> descrNode, Action<string, string> reportDiagnostic)
        {
            List<AvatarStateEntry> result = new List<AvatarStateEntry>();
            IList<object> list = descrNode.GetObjectList("states");
            int index = 0;
            foreach (object item in list)
            {
                if (item is IDictionary<string, object> dict)
                {
                    result.Add(new AvatarStateEntry(dict));
                }
                else
                {
                    reportDiagnostic(string.Format("{0}[{1}]", "states", index), "Запись состояния должна быть объектом");
                }

                index++;
            }

            return result;
        }
    }
}
