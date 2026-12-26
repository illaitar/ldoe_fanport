// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Grading.Descriptions.GradingDialogViewDescription
using System;
using System.Collections.Generic;
using System.Linq;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.Grading.Descriptions
{
    public class GradingDialogViewDescription
    {
        private readonly List<ValueTuple<int, string>> _chances = new List<ValueTuple<int, string>>();
        private readonly IDictionary<string, GradingDialogGradeViewDescription> _grades = new Dictionary<string, GradingDialogGradeViewDescription>();

        // PORTED_RVA: 0x50cd478
        public string ShopDialogId { get; }

        // PORTED_RVA: 0x50cd480
        public GradingDialogViewDescription(IDictionary<string, object> node)
        {
            ShopDialogId = node.GetString("shop_category", string.Empty);
            foreach (object obj in node.GetObjectList("chance"))
            {
                IList<object> pair = (IList<object>)obj;
                _chances.Add(new ValueTuple<int, string>(Convert.ToInt32(pair[0]), pair[1].ToString()));
            }

            foreach (KeyValuePair<string, object> kvp in node.GetNode("grade_actions"))
            {
                _grades[kvp.Key] = new GradingDialogGradeViewDescription((IDictionary<string, object>)kvp.Value);
            }
        }

        // PORTED_RVA: 0x50cddd8
        public GradingDialogGradeViewDescription GetGrade(string key)
        {
            _grades.TryGetValue(key, out GradingDialogGradeViewDescription result);
            return result;
        }

        // PORTED_RVA: 0x50cde9c
        public string GetChance(int grade)
        {
            foreach ((int minGrade, string chance) in _chances)
            {
                if (minGrade >= grade)
                {
                    return chance;
                }
            }

            return _chances.First().Item2;
        }
    }
}
