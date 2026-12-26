// PORTED_CLASS: Assets.Core.Models.Builder.CookingWorkbench.CookingRecipeDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.Builder.CookingWorkbench
{
    public class CookingRecipeDescription
    {
        // PORTED_RVA: 0x5ed9790
        public IList<HashSet<string>> Ingredients { get; }
        // PORTED_RVA: 0x5ed9798
        public IList<string> Rewards { get; }
        // PORTED_RVA: 0x5ed97a0
        public string Requirement { get; }
        // PORTED_RVA: 0x5ed97a8
        public string CookingTime { get; }
        // PORTED_RVA: 0x5ed97b0
        public string GradePairRuleAmount { get; }

        // PORTED_RVA: 0x5ed97b8
        public CookingRecipeDescription(IDictionary<string, object> node)
        {
            Requirement = node.GetString("requirement", string.Empty);
            Ingredients = node.GetListHashSetString("ingredients");
            Rewards = node.GetStringList("reward_stacks");
            CookingTime = node.GetString("time", string.Empty);
            GradePairRuleAmount = node.GetString("grade_pair_rule_amount", string.Empty);
        }

        // PORTED_RVA: 0x5ed992c
        public CookingRecipeDescription(string time, string rewardStack, string requirement)
        {
            Requirement = requirement;
            Ingredients = new List<HashSet<string>>();
            Rewards = new List<string> { rewardStack };
            CookingTime = time;
            GradePairRuleAmount = "min_grade_selector";
        }

        // PORTED_RVA: 0x5ed9ad8
        public bool CheckPrice(List<IInventoryCell> cells)
        {
            List<string> stackIds = new List<string>(4);
            foreach (IInventoryCell cell in cells)
            {
                if (!cell.IsEmpty())
                {
                    stackIds.Add(cell.Stack.Id);
                }
            }
            HashSet<HashSet<string>> remainingIngredients = new HashSet<HashSet<string>>(Ingredients);
            foreach (HashSet<string> ingredientGroup in Ingredients)
            {
                for (int i = 0; i < stackIds.Count; i++)
                {
                    if (ingredientGroup.Contains(stackIds[i]))
                    {
                        stackIds.RemoveAt(i);
                        remainingIngredients.Remove(ingredientGroup);
                        break;
                    }
                }
            }
            return stackIds.Count == 0 && remainingIngredients.Count == 0;
        }

        // PORTED_RVA: 0x5eda204
        public int GetGrade(IEntity player, List<IInventoryCell> cells)
        {
            List<double> grades = new List<double>(5);
            foreach (IInventoryCell cell in cells)
            {
                if (cell.Stack is FishInventoryStack fishStack)
                {
                    grades.Add(fishStack.FishDescription.Grade);
                }
                else
                {
                    grades.Add(0);
                }
            }
            if (grades.Count == 0)
            {
                return 0;
            }
            if (grades.Count == 1)
            {
                return (int)Math.Round(grades[0]);
            }
            List<double> nextGrades = new List<double>(5);
            IAmount pairAmount = player.Context.References.Amounts[GradePairRuleAmount].Amount;
            while (grades.Count > 1)
            {
                int i = 0;
                while (grades.Count > 1 && i * 2 < grades.Count)
                {
                    Arguments.Arguments args = new Arguments.Arguments();
                    args.AddDouble("first", grades[i * 2]);
                    args.AddDouble("second", grades[i * 2 + 1]);
                    nextGrades.Add(pairAmount.Generate(player, args));
                    i++;
                    if (i * 2 < grades.Count && i * 2 + 1 > grades.Count)
                    {
                        nextGrades.Add(grades[i * 2]);
                    }
                }
                grades.Clear();
                grades.AddRange(nextGrades);
                nextGrades.Clear();
            }
            return (int)Math.Round(grades[0]);
        }
    }
}
