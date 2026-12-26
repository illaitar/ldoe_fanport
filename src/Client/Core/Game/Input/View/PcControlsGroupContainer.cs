using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Core.Game.Input.View
{
    public class PcControlsGroupContainer : MonoBehaviour
    {
        public CustomText Title;
        public List<PcControlButtonContainer> ButtonContainers;
        [HideInInspector]
        public string GroupName;

        public PcControlsGroupContainer()
        {
        }
    }
}
