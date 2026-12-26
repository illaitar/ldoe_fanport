// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Containers.BuildPipeButtonsContainer
using Assets.Core.Any;
using Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons;
using Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Containers
{
    public class BuildPipeButtonsContainer : MonoBehaviour
    {
        public GameObject Root;
        public RectTransform RectTransform;
        public FollowPoint FollowPoint;
        [Space]
        public Button BuildButton;
        public GameObject BuildButtonGo;
        public Button RepairButton;
        public GameObject RepairButtonGo;
        public Button DeleteButton;
        public GameObject DeleteButtonGo;
        public Button CloseButton;
        public GameObject CloseButtonGo;
        [Space]
        public BuilderTooltipController Tooltip;

        // PORTED_RVA: 0x5d2a4c8
        public void SetEnable(bool value)
        {
            Root.SetSafeActive(value);
        }

        // PORTED_RVA: 0x5d2a4d4
        public void DrawEditPipe()
        {
            BuildButtonGo.SetSafeActive(false);
            RepairButtonGo.SetSafeActive(false);
            DeleteButtonGo.SetSafeActive(true);
            CloseButtonGo.SetSafeActive(true);
        }

        // PORTED_RVA: 0x5d2a520
        public void DrawBuildNewPipe()
        {
            BuildButtonGo.SetSafeActive(true);
            RepairButtonGo.SetSafeActive(false);
            DeleteButtonGo.SetSafeActive(false);
            CloseButtonGo.SetSafeActive(true);
        }

        // PORTED_RVA: 0x5d2a56c
        public BuildPipeButtonsContainer()
        {
        }
    }
}
