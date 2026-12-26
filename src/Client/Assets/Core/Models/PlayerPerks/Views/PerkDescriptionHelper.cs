// PORTED_CLASS: Assets.Core.Models.PlayerPerks.Views.PerkDescriptionHelper
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.PlayerPerks.Views
{
    public static class PerkDescriptionHelper
    {
        // PORTED_RVA: 0x5c99484
        public static void GetTexts(PlayerPerkView view, int grade, out string caption, out string description, out object[] amounts)
        {
            caption = view.Caption;
            description = view.Description;
            amounts = view.DescriptionAmounts;
            if (!view.Grades.TryGetValue(grade.ToString(), out PlayerPerkGradeView gradeView))
            {
                return;
            }
            if (!string.IsNullOrEmpty(gradeView.Caption))
            {
                caption = gradeView.Caption;
            }
            if (!string.IsNullOrEmpty(gradeView.Description))
            {
                description = gradeView.Description;
            }
            if (gradeView.DescriptionAmounts.Length != 0)
            {
                amounts = gradeView.DescriptionAmounts;
            }
        }

        // PORTED_RVA: 0x5c995d0
        public static object[] ResolveAmounts(object[] rawAmounts, IEntity entity)
        {
            if (rawAmounts.Length == 0)
            {
                return rawAmounts;
            }
            object[] resolved = new object[rawAmounts.Length];
            for (int i = 0; i < resolved.Length; i++)
            {
                IAmount amount = Description.Description.BuildTypedDescription<IAmount>(new object[] { rawAmounts[i] });
                resolved[i] = amount.Generate(entity, null);
            }
            return resolved;
        }
    }
}
