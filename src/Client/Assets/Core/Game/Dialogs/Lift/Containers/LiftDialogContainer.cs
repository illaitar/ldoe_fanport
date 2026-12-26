// PORTED_CLASS: Assets.Core.Game.Dialogs.Lift.Containers.LiftDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Dialogs.Lift.Controller;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Lift.Containers
{
    public class LiftDialogContainer : MonoBehaviour
    {
        public GameObject Root;
        public GameObject Border;
        public Color CurrentSlot;
        public Color AvailableSlot;
        public Color LockedSlot;
        public List<LiftDialogSlotController> Slots;
        public RotateAnimation Animation;
        public RectTransform MarkerTransform;

        // PORTED_RVA: 0x4fcc844
        public LiftDialogContainer()
        {
        }
    }
}
