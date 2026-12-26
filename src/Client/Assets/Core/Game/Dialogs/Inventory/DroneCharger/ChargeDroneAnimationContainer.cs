// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.DroneCharger.ChargeDroneAnimationContainer
using System.Collections.Generic;
using Assets.Core.Game.UI.CircleAnimation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.DroneCharger
{
    public class ChargeDroneAnimationContainer : MonoBehaviour
    {
        [SpaceAttribute]
        public Color DefaultColorOfItemForChargeAnimations;
        public List<Animation> ChargeAnimations;
        public List<Image> ItemsForChargeAnimations;
        [SpaceAttribute]
        public CustomText Tip;
        [SpaceAttribute]
        public GameObject TimerGO;
        public CustomText TimerText;
        [HeaderAttribute("Charge Segments")]
        public CircleAnimationController ChargeDroneSegmentAnimationController;
        public CircleSegmentController ChargeDroneSegmentBackgroundController;

        // PORTED_RVA: 0x50ec600
        public ChargeDroneAnimationContainer()
        {
        }
    }
}
