// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionPreviewRig
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets;
using Assets.Core.UI.Common.RawImageModel;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Companions
{
    public sealed class CompanionPreviewRig : MonoBehaviour
    {
        public RawImageModelContainer Renderer;
        public Transform CharacterPlacer;
        public HeroRotation Rotator;

        // PORTED_RVA: 0x530da1c
        public CompanionPreviewRig()
        {
        }
    }
}
