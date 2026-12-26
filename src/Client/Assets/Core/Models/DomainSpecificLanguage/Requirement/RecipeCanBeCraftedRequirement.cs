// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RecipeCanBeCraftedRequirement
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Recipe;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class RecipeCanBeCraftedRequirement : Requirement
    {
        private readonly string _recipeId;
        private readonly int _amount;

        // PORTED_RVA: 0x47748c4
        public RecipeCanBeCraftedRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _recipeId = descrNode.GetString("recipe_id", "");
            _amount = Math.Max(1, descrNode.GetInt("amount", 1));
        }

        // PORTED_RVA: 0x47749e8
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            RecipeDescription recipe = entity.Context.References.Recipes[_recipeId];
            if (!recipe.Requirement.Check(entity, arguments))
            {
                return false;
            }
            if (!recipe.LimitRequirement.Check(entity, arguments))
            {
                return false;
            }
            return recipe.Price.Check(entity, arguments, _amount);
        }
    }
}
