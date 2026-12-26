// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI.MercenariesUiContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Tween;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons.Settings;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI
{
    public class MercenariesUiContainer : MonoBehaviour
    {
        public GameObject RootGo;
        public CanvasGroup MainUiCanvasGroup;
        public AlphaAnimation RootAnimation;
        public SettingsController SettingsController;
        public MercenariesButtonsCollectionController MercenariesButtonsCollectionController;
        public BackHomeButtonController BackHomeButtonController;
        public MercenariesProgressController MercenariesProgressController;
        public BattlerAttackController BattlerAttackController;
        public MercenariesSkipButton SkipButton;
        public BattlerTimerContainer BattlerTimerContainer;

        // PORTED_RVA: 0x4cf9a5c
        public MercenariesUiContainer()
        {
        }
    }
}
