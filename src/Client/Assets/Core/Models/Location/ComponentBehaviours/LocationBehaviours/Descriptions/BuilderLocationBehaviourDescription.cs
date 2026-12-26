// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions.BuilderLocationBehaviourDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Builder.BuilderCategories.Descriptions;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions
{
    public class BuilderLocationBehaviourDescription : LocationBehaviourDescriptionBase
    {
        private readonly string _builderCategoriesViewComponentId;
        private readonly List<string> _categories;

        // PORTED_RVA: 0x5d3e1d0
        public BuilderLocationBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _builderCategoriesViewComponentId = descrNode.GetString("vcid_builder_categories", string.Empty);
            _categories = descrNode.GetStringList("categories");
        }

        // PORTED_RVA: 0x5d3e2ac
        public override IEnumerable<string> GetComponentIds()
        {
            yield break;
        }

        // PORTED_RVA: 0x5d3e34c
        public override IEnumerable<Tuple<string, string>> GetDynamicComponentIds(string uid)
        {
            throw new Exception("Not using dynamic components");
        }

        // PORTED_RVA: 0x5d3e398
        public override IEnumerable<string> GetComponentViewIds()
        {
            yield return _builderCategoriesViewComponentId;
        }

        // PORTED_RVA: 0x5d3e44c
        public void InitBuilderCategories(References references, LocationModelView locationView)
        {
            var builderCategories = references.BuilderCategories;
            BuilderCategoriesLocationViewComponent viewComponent = locationView.GetLocationViewComponent<BuilderCategoriesLocationViewComponent>(_builderCategoriesViewComponentId);
            foreach (string category in _categories)
            {
                IBuilderCategoryDescription categoryDescription = builderCategories[category];
                viewComponent.AddCategory(categoryDescription);
            }
        }
    }
}
