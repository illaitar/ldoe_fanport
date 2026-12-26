// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Fishing.FishingUiController
namespace Assets.Core.Game.Battle.Gui.Fishing
{
    public class FishingUiController : global::Assets.Core.Game.ControllerBase
    {
        public global::UnityEngine.GameObject Root;
        public global::UnityEngine.RectTransform RootTransform;
        public global::UnityEngine.RectTransform FloaterTransform;
        public global::Assets.Core.Game.Battle.Gui.Fishing.UiElementLevelController FishLevelController;
        public global::Assets.Core.Game.Battle.Gui.Fishing.UiElementLevelController FloaterLevelController;
        public global::Assets.Core.Game.Battle.Gui.Fishing.UiElementLevelController ChestLevelController;
        public global::Assets.Core.Game.Battle.Gui.Fishing.NoiseAnimator FishAnimator;
        public global::Assets.Core.Game.Battle.Gui.Fishing.NoiseAnimator ChestAnimator;
        public global::UnityEngine.UI.Image ProgressLevel;
        public global::UnityEngine.UI.Image ChestProgressLevel;
        public global::UnityEngine.GameObject RegularFishIcon;
        public global::UnityEngine.GameObject RareFishIcon;
        public global::UnityEngine.GameObject Chest;
        private bool _attached;
        private global::Assets.Core.Models.Minigames.IFishingMinigame _minigame;

        // PORTED_RVA: 0x4ca47fc
        public void Init(global::Assets.Core.Models.Minigames.IFishingMinigame minigame, global::UnityEngine.Vector3 offset)
        {
            _minigame = minigame;
            RootTransform.localPosition = offset;
            Attach();
            FishAnimator.Init();
            ChestAnimator.Init();
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(Root, true);
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(Chest, false);
            UpdateFishIcon();
        }

        // PORTED_RVA: 0x4ca4960
        private void UpdateFishIcon()
        {
            bool isRare = _minigame.FishGrade > 1;
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(RegularFishIcon, !isRare);
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(RareFishIcon, isRare);
        }

        // PORTED_RVA: 0x4ca4a34
        private void OnLateUpdate()
        {
            ProgressLevel.fillAmount = (_minigame.FishHealthMax - _minigame.CurrentFishHealth) / _minigame.FishHealthMax;
            float floaterHeight = _minigame.FloaterSize * (FloaterLevelController.MaxLevel - FloaterLevelController.MinLevel);
            FloaterTransform.sizeDelta = new global::UnityEngine.Vector2(FloaterTransform.rect.width, floaterHeight);
            FloaterLevelController.SetLevel(_minigame.CurrentFloaterPosition);
            FishLevelController.SetLevel(_minigame.CurrentFishPosition);
            FishAnimator.Animate(_minigame.FishDamaged);
        }

        // PORTED_RVA: 0x4ca4e90
        public void SetShowChest(bool show)
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(Chest, show);
        }

        // PORTED_RVA: 0x4ca4e9c
        public void SetAnimateChest(bool animate)
        {
            ChestAnimator.Animate(animate);
        }

        // PORTED_RVA: 0x4ca4eb8
        public void SetChestLevel(float level)
        {
            ChestLevelController.SetLevel(level);
        }

        // PORTED_RVA: 0x4ca4ecc
        public void SetChestProgress(float progress)
        {
            ChestProgressLevel.fillAmount = progress;
        }

        // PORTED_RVA: 0x4ca48a4
        private void Attach()
        {
            if (!_attached)
            {
                global::Assets.Core.Any.Tween.TweeAnimationManager.OnLateUpdate += OnLateUpdate;
                _attached = true;
            }
        }

        // PORTED_RVA: 0x4ca4ee4
        private void Detach()
        {
            if (_attached)
            {
                global::Assets.Core.Any.Tween.TweeAnimationManager.OnLateUpdate -= OnLateUpdate;
                _attached = false;
            }
        }

        // PORTED_RVA: 0x4ca4f6c
        public override void Dispose()
        {
            Detach();
            FishAnimator.Dispose();
            ChestAnimator.Dispose();
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(Root, false);
        }

        // PORTED_RVA: 0x4ca4fb8
        public FishingUiController()
        {
        }
    }
}
