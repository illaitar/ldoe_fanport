// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.QuickButtonContainer
using Assets.Core.Any.PrefabInstanceVariantSelector;
using Assets.Core.Game.Battle.Gui.MainUI.Dpad;
using Assets.Core.Game.UI;
using Assets.Core.Game.UI.State;
using Assets.Core.Models.Entity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class QuickButtonContainer : PushButtonContainer
    {
        [Space]
        public Image Icon;
        public CustomText CountLabel;
        [Space]
        public StateGameObject DroneDurabilityVisibilityState;
        public CircleProgressView DurabilityProgressView;
        public QuickButtonDpadController DpadController;
        [Space]
        public PrefabVariantSelector DpadControllerSelector;
        [Space]
        public float DisabledAlpha = 0.3f;

        // PORTED_RVA: 0x4d082c4
        // PORTED_RVA: 0x4d082cc
        [field: SerializeField]
        public StateElementBase LockState { get; private set; }

        // PORTED_RVA: 0x4d082d4
        // PORTED_RVA: 0x4d082dc
        [field: SerializeField]
        public CustomText LockTipText { get; private set; }

        // PORTED_RVA: 0x4d082e4
        // PORTED_RVA: 0x4d082ec
        [field: SerializeField]
        public GameObject LockTipGo { get; private set; }

        // PORTED_RVA: 0x4d082f4
        public void Init(EntityContext context)
        {
            DpadController = DpadControllerSelector.Select<QuickButtonDpadController>(context);
            SetDpadControllerVisibility(false);
            DroneDurabilityVisibilityState.State = 0;
        }

        // PORTED_RVA: 0x4d08380
        public void SetDpadControllerVisibility(bool isVisible)
        {
            DpadController.gameObject.SetActive(isVisible);
            DpadController.SetEnabled(isVisible);
        }

        // PORTED_RVA: 0x4d083d0
        public void SetDroneDurabilityVisibility(bool isVisible)
        {
            DroneDurabilityVisibilityState.State = isVisible ? 1 : 0;
        }

        // PORTED_RVA: 0x4d083f0
        public void SetDroneDurability(float fillAmount)
        {
            DurabilityProgressView.SetCurrentProgress(fillAmount);
        }

        // PORTED_RVA: 0x4d08408
        public void SetDroneMaxDurability(float maxValue)
        {
            DurabilityProgressView.SetMaxProgress(maxValue);
        }

        // PORTED_RVA: 0x4d08420
        public void SetDroneDurabilityCount(int count)
        {
            DurabilityProgressView.SetSectionCount(count);
        }

        // PORTED_RVA: 0x4d08438
        public QuickButtonContainer()
        {
        }
    }
}
