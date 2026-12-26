// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.AvatarStatEntry
using System;
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Attributes;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    public sealed class AvatarStatEntry
    {
        public const string JsonKey = "stats";

        // PORTED_RVA: 0x44dfa20
        [FieldLabel(null)]
        public string Stat { get; }

        // PORTED_RVA: 0x44dfa28
        [FieldLabel(null)]
        public AvatarStatOperation Operation { get; }

        // PORTED_RVA: 0x44dfa30
        [FieldLabel(null)]
        public float Value { get; }

        // PORTED_RVA: 0x44dfa38
        public AvatarStatEntry(IDictionary<string, object> data)
        {
            Stat = data.GetString("stat", string.Empty);
            string opRaw = data.GetString("operation", "set");
            Operation = Enum.TryParse(opRaw, true, out AvatarStatOperation parsed) ? parsed : AvatarStatOperation.Set;
            Value = (float)data.GetDouble("value", 0d);
        }

        // PORTED_RVA: 0x44dfba0
        public static List<AvatarStatEntry> ParseList(IDictionary<string, object> descrNode, Action<string, string> reportDiagnostic)
        {
            List<AvatarStatEntry> result = new List<AvatarStatEntry>();
            IList<object> list = descrNode.GetObjectList("stats");
            int index = 0;
            foreach (object item in list)
            {
                if (item is IDictionary<string, object> dict)
                {
                    result.Add(new AvatarStatEntry(dict));
                }
                else
                {
                    reportDiagnostic(string.Format("{0}[{1}]", "stats", index), "Запись стата должна быть объектом");
                }

                index++;
            }

            return result;
        }

        // PORTED_RVA: 0x44e0014
        public static double Apply(AvatarStatOperation operation, double current, float value)
        {
            if (operation == AvatarStatOperation.Multiply)
            {
                return current * value;
            }

            if (operation == AvatarStatOperation.Add)
            {
                return current + value;
            }

            return value;
        }
    }
}
