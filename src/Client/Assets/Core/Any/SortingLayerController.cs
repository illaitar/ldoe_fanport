// PORTED_CLASS: Assets.Core.Any.SortingLayerController
using UnityEngine;

namespace Assets.Core.Any
{
    [ExecuteInEditMode]
    public class SortingLayerController : MonoBehaviour
    {
        public Renderer Renderer;
        public string SortingLayer;
        public int SortingOrder;

        // PORTED_RVA: 0x532b1e0
        public void OnEnable()
        {
            Renderer.sortingLayerName = SortingLayer;
            Renderer.sortingOrder = SortingOrder;
        }

        // PORTED_RVA: 0x532b218
        public SortingLayerController()
        {
        }
    }
}
