// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.BuildButtonsContainer
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.ButtonsBehaviors;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons
{
    public class BuildButtonsContainer : MonoBehaviour
    {
        [Space]
        public GameObject RootGo;
        public GameObject Background;
        [Space]
        public FollowUi FollowUi;
        [Space]
        public BuilderTooltipController Tooltip;
        [Space]
        public List<BaseBuildButtonController> Buttons;

        // PORTED_RVA: 0x4cbec3c
        public BuildButtonsContainer()
        {
        }
    }
}
