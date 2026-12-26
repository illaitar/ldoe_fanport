// PORTED_CLASS: Assets.Core.Models.Cooking.Views.CookingGradeViews
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Cooking.Views
{
    public class CookingGradeViews
    {
        public IDictionary<string, CookingGradeView> RecipeGrades { get; }
        public Color DefaultTextColor { get; }

        // PORTED_RVA: 0x5e33128
        public CookingGradeViews(IDictionary<string, object> descrNode)
        {
            DefaultTextColor = descrNode.GetNode("default_result_text_color").GetColor32("color");
            IDictionary<string, object> recipeGradesNode = descrNode.GetNode("recipe_grades");
            RecipeGrades = new Descriptions<CookingGradeView>();
            foreach (KeyValuePair<string, object> pair in recipeGradesNode)
            {
                RecipeGrades[pair.Key] = new CookingGradeView(pair.Key, (IDictionary<string, object>)pair.Value, DefaultTextColor);
            }
        }
    }
}
