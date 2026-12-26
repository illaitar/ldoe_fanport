// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.StatusBar.StatusContainer
using System.Collections.Generic;
using Assets.Core.Any;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.StatusBar
{
    public class StatusContainer : MonoBehaviour
    {
        public FollowUi PlayerFollowUi;
        public FollowUi DogFollowUi;
        public FollowUi RobodogFollowUi;
        public CanvasGroup StatusCanvasGroup;
        public FollowNotifyController FollowNotifyController;
        public FollowFishingNotifyController FollowFishingNotifyController;
        public FollowFishingChestNotifyController FollowFishingChestNotifyController;
        public StatusItemContainer HungerStatusContainer;
        public StatusItemContainer ThirstStatusContainer;
        public StatusItemContainer DefecateStatusContainer;
        public StatusItemContainer CleanlinessStatusContainer;
        public StatusItemContainer RadiationDamageStatusContainer;
        public StatusItemContainer ColdStatusContainer;
        public StatusItemContainer DogWearinessStatusContainer;
        public StatusItemContainer RobodogWearinessStatusContainer;
        public StatusItemContainer SporePoisonStatusContainer;
        public StatusItemContainer SwampWaterStatusContainer;
        public StatusItemContainer StackableRadiationStatusContainer;
        public List<EffectStatusController> EffectStatusControllers;

        // PORTED_RVA: 0x4ccf27c
        public StatusContainer()
        {
        }
    }
}
