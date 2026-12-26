// PORTED_CLASS: Assets.Core.Models.Minigames.Views.FishingMinigameViewBase`3
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.Fishing;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Models.Minigames.Views
{
    public class FishingMinigameViewBase<T, TD, V> : MinigameViewBase<T, V>
        where T : FishingMinigameBase<TD>
        where TD : FishingMinigameDescription
        where V : FishingMinigameViewDescription
    {
        protected float TotalScale = 5f;
        protected FishingUiController FishingUiController;

        // PORTED_RVA: 0x6b8e5b8
        protected FishingMinigameViewBase(GameManager manager, BattleController battleController, T minigame, V description)
            : base(manager, battleController, minigame, description)
        {
        }

        // PORTED_RVA: 0x6b8e5e0
        public override void Init()
        {
            AttachMinigame();
            FishingUiController = BattleController.BattleUiController.Container.FishingUiController;
            FishingUiController.Init(Minigame, GetOffset());
        }

        // PORTED_RVA: 0x6b8e668
        private Vector3 GetOffset()
        {
            return CheckCharacterLeftRotation() ? Description.LeftOffset : Description.RightOffset;
        }

        // PORTED_RVA: 0x6b8e6b8
        private bool CheckCharacterLeftRotation()
        {
            float y = Manager.Player.Character.Rotation.y;
            return y < 70f || y > 250f;
        }

        // PORTED_RVA: 0x6b8e70c
        private void AttachMinigame()
        {
            Minigame.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x6b8e780
        private void DetachMinigame()
        {
            Minigame.OnUpdate -= OnUpdate;
        }

        // PORTED_RVA: 0x6b8e7f4
        protected virtual void OnUpdate(float delta)
        {
        }

        // PORTED_RVA: 0x6b8e7f8
        public override void Dispose()
        {
            DetachMinigame();
            FishingUiController.Dispose();
        }
    }
}
