// PORTED_CLASS: Assets.Core.Game.GlobalMap.MapUI.Buttons.SpeedUpButton.SpeedUpButtonContainer
using Assets.Core.Any;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.GlobalMap.MapUI.Buttons.SpeedUpButton
{
    public class SpeedUpButtonContainer : MonoBehaviour
    {
        public GameObject CacheGameObject;

        public CustomText Text;

        public Button ActionButton;

        public FollowPoint FollowPoint;

        // PORTED_RVA: 0x4852ca0
        public SpeedUpButtonContainer()
        {
        }
    }
}
