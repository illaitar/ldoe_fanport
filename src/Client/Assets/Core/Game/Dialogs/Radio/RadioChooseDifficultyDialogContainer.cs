// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioChooseDifficultyDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Game.UI.State;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Radio
{
    public class RadioChooseDifficultyDialogContainer : MonoBehaviour
    {
        public List<RadioDifficultyPanelContainer> Panels;
        [Space]
        public ScrollRect DifficultyScroll;
        public LineAnimation ScrollAnimation;
        [Space]
        public StateGroup ChooseState;
        public StateElementBase LockContainer;

        // PORTED_RVA: 0x4eca834
        public RadioChooseDifficultyDialogContainer()
        {
        }
    }
}
