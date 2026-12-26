// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.Containers.RecipeCategoryFilterContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;
using Assets.Core.Game.Dialogs.Craft.Controllers;

namespace Assets.Core.Game.Dialogs.Craft.Containers
{
    public class RecipeCategoryFilterContainer : MonoBehaviour
    {
        [SerializeField]
        private Transform _root;
        [SerializeField]
        private RecipeCategoryButtonController _categoryButtonPrefab;

        // PORTED_RVA: 0x521f79c
        public RecipeCategoryButtonController CreateCategory()
        {
            return Instantiate(_categoryButtonPrefab, _root);
        }

        // PORTED_RVA: 0x521fed4
        public void ClearCategories()
        {
            foreach (Transform child in _root)
            {
                Destroy(child.gameObject);
            }
        }

        // PORTED_RVA: 0x5221f0c
        public RecipeCategoryFilterContainer()
        {
        }
    }
}
