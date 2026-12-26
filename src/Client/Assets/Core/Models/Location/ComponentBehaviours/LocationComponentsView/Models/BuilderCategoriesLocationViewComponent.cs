// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models.BuilderCategoriesLocationViewComponent
using System;
using System.Collections.Generic;
using Assets.Core.Models.Builder.BuilderCategories.Descriptions;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Descriptions;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models
{
    public class BuilderCategoriesLocationViewComponent : LocationComponentViewBase<SimpleLocationComponentViewDescription>
    {
        private readonly HashSet<IBuilderCategoryDescription> _categories;

        // PORTED_RVA: 0x5d26534
        // PORTED_RVA: 0x5d266f0
        public event Action<IBuilderCategoryDescription> CategoryAdded;

        // PORTED_RVA: 0x5d2ce20
        // PORTED_RVA: 0x5d2ced0
        public event Action<IBuilderCategoryDescription> CategoryRemoved;

        // PORTED_RVA: 0x5d2cf80
        public IEnumerable<IBuilderCategoryDescription> Categories => _categories;

        // PORTED_RVA: 0x5d2cf88
        public BuilderCategoriesLocationViewComponent(SimpleLocationComponentViewDescription description, LocationModelView locationView)
            : base(description, locationView)
        {
            _categories = new HashSet<IBuilderCategoryDescription>();
        }

        // PORTED_RVA: 0x5d2d03c
        public void AddCategory(IBuilderCategoryDescription categoryDescription)
        {
            if (!_categories.Contains(categoryDescription))
            {
                _categories.Add(categoryDescription);
                CategoryAdded?.Invoke(categoryDescription);
            }
        }

        // PORTED_RVA: 0x5d2d0e8
        public void RemoveCategory(IBuilderCategoryDescription categoryDescription)
        {
            if (_categories.Contains(categoryDescription))
            {
                _categories.Add(categoryDescription);
                CategoryRemoved?.Invoke(categoryDescription);
            }
        }
    }
}
