// PORTED_CLASS: Assets.Core.Models.Minigames.Views.FishingWithChestMinigameView
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Models.Minigames.Views
{
    public class FishingWithChestMinigameView : FishingMinigameViewBase<FishingWithChestMinigame, FishingWithChestMinigameDescription, FishingMinigameViewDescription>
    {
        private GameObject _chestGo;
        private GameObject _chestProgressGo;

        // PORTED_RVA: 0x5cce0b0
        public FishingWithChestMinigameView(GameManager manager, BattleController battleController, FishingWithChestMinigame minigame, FishingMinigameViewDescription description)
            : base(manager, battleController, minigame, description)
        {
        }

        // PORTED_RVA: 0x5cce128
        public override void Init()
        {
            base.Init();
            AttachMinigame();
            FishingUiController.SetShowChest(false);
        }

        // PORTED_RVA: 0x5cce190
        private void AttachMinigame()
        {
            Minigame.OnChestShow += OnChestShow;
            Minigame.OnChestOpened += OnChestOpened;
        }

        // PORTED_RVA: 0x5cce260
        private void DetachMinigame()
        {
            Minigame.OnChestShow -= OnChestShow;
            Minigame.OnChestOpened -= OnChestOpened;
        }

        // PORTED_RVA: 0x5cce330
        private void OnChestOpened()
        {
            FishingUiController.SetShowChest(false);
        }

        // PORTED_RVA: 0x5cce34c
        private void OnChestShow()
        {
            FishingUiController.SetShowChest(true);
            FishingUiController.SetChestLevel(Minigame.CurrentChestPosition);
        }

        // PORTED_RVA: 0x5cce38c
        protected override void OnUpdate(float delta)
        {
            base.OnUpdate(delta);
            FishingUiController.SetChestProgress(Minigame.CurrentChestOpenTime / Minigame.TotalChestOpenTime);
            FishingUiController.SetAnimateChest(Minigame.ChestOpening);
        }

        // PORTED_RVA: 0x5cce428
        public override void Dispose()
        {
            base.Dispose();
            DetachMinigame();
        }
    }
}
