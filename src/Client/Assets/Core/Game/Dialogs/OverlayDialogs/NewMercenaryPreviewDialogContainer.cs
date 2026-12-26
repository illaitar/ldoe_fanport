// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.NewMercenaryPreviewDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Dialogs.Barracks;
using Assets.Core.Game.Dialogs.Expeditions;
using Assets.Core.Game.UI.State;
using Assets.Core.UI.Common.RawImageModel;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class NewMercenaryPreviewDialogContainer : MonoBehaviour
    {
        public Transform CharacterPlacer;
        public RawImageModelContainer ModelRenderer;
        public CustomText MercenaryName;
        public MercenaryShortStatController MercenaryShortStatController;
        public MercenaryGearScoreController MercenaryGearScoreController;
        public MercenaryFractionController MercenaryFractionController;
        public MercenaryRoleController MercenaryRoleController;
        public List<NewMercenaryPerkController> Perks;
        public MercenaryFullStatController MercenaryFullStatController;
        public StateGroup TabState;
        public ScrollRect Scroll;
        public List<LineAnimation> Animations;

        // PORTED_RVA: 0x4f14290
        public NewMercenaryPreviewDialogContainer()
        {
        }
    }
}
