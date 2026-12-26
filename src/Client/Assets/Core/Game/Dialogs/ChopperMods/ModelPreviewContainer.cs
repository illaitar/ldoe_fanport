// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.ModelPreviewContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class ModelPreviewContainer : MonoBehaviour
    {
        public GameObject Root;
        public Model3DPreviewController Preview;
        public Material DisabledBikeMaterial;

        // PORTED_RVA: 0x5270d58
        public ModelPreviewContainer()
        {
        }
    }
}
