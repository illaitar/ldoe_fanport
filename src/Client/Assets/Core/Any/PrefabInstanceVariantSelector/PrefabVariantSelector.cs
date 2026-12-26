// PORTED_CLASS: Assets.Core.Any.PrefabInstanceVariantSelector.PrefabVariantSelector
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Models.Entity;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Assets.Core.Any.PrefabInstanceVariantSelector
{
    public class PrefabVariantSelector : MonoBehaviour
    {
        [SerializeField]
        private List<PrefabInstanceVariant> _variants;

        // PORTED_RVA: 0x679ca90
        public T Select<T>(EntityContext context) where T : MonoBehaviour
        {
            GameObject selected = null;
            List<GameObject> toDestroy = new List<GameObject>(5);
            if (_variants.Count > 1)
            {
                foreach (PrefabInstanceVariant variant in _variants)
                {
                    if (context.References.Requirements[variant.RequirementId].Requirement.Check(context.Player, context.Arguments))
                    {
                        variant.Target.SetActive(true);
                        selected = variant.Target;
                    }
                    else
                    {
                        toDestroy.Add(variant.Target);
                        variant.Target.SetActive(false);
                    }
                }
            }
            else
            {
                selected = _variants[0].Target;
            }

            foreach (GameObject go in toDestroy)
            {
                Object.Destroy(go);
            }

            T component = selected != null ? selected.GetComponent<T>() : null;
            return component;
        }

        // PORTED_RVA: 0x679d058
        public T Select<T>(BundleLoader loader, EntityContext context) where T : MonoBehaviour
        {
            AssetReference selectedAsset = null;
            foreach (PrefabInstanceVariant variant in _variants)
            {
                if (context.References.Requirements[variant.RequirementId].Requirement.Check(context.Player, context.Arguments))
                {
                    variant.Target.SetActive(true);
                    selectedAsset = variant.AssetReference;
                }
                else
                {
                    variant.Target.SetActive(false);
                }
            }

            return selectedAsset != null ? loader.Get<T>((string)selectedAsset.RuntimeKey) : null;
        }

        // PORTED_RVA: 0x5340fd8
        public PrefabVariantSelector()
        {
        }
    }
}
