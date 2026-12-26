// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.Containers.Weapon3DModelContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.UI.Common.RawImageModel;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.WeaponTable.Containers
{
    public class Weapon3DModelContainer : MonoBehaviour
    {
        public Transform WeaponPlacer;
        public PlacerRootRatatorController PlacerRatator;
        public RawImageModelContainer ModelRenderer;

        // PORTED_RVA: 0x4dc7520
        public Weapon3DModelContainer()
        {
        }
    }
}
