// PORTED_CLASS: Assets.Core.Models.Minigames.FishingWithChestMinigame
using System;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.Minigames
{
    public class FishingWithChestMinigame : FishingMinigameBase<FishingWithChestMinigameDescription>
    {
        private float _showHealth;
        private float _showTime;

        // PORTED_RVA: 0x5ccce5c
        public event Action OnChestShow;

        // PORTED_RVA: 0x5cccf94
        public event Action OnChestOpened;

        public bool ChestShow { get; private set; }
        public float CurrentChestPosition { get; private set; }
        public float CurrentChestOpenTime { get; private set; }
        public float TotalChestOpenTime { get; private set; }
        public bool ChestOpened { get; private set; }
        public bool ChestOpening { get; private set; }

        // PORTED_RVA: 0x5ccd12c
        public FishingWithChestMinigame(BattleContext context, FishingWithChestMinigameDescription description)
            : base(context, description)
        {
        }

        // PORTED_RVA: 0x5ccd18c
        public override void Init(BattleContext battleContext, Arguments.Arguments arguments)
        {
            base.Init(battleContext, arguments);
            _showHealth = (float)Description.ChestShowHealth.Generate(Player, Arguments);
            _showTime = (float)Description.ChestTimeShow.Generate(Player, Arguments);
            TotalChestOpenTime = (float)Description.ChestOpenTime.Generate(Player, Arguments);
            CurrentChestPosition = (float)Description.ChestPosition.Generate(Player, Arguments);
        }

        // PORTED_RVA: 0x5ccd404
        public override void Update(float delta)
        {
            base.Update(delta);
            if (!ChestShown())
            {
                if (CheckShowChest())
                {
                    ShowChest();
                }
            }
            else
            {
                UpdateChestPosition(delta);
                UpdateChestState(delta);
            }
        }

        // PORTED_RVA: 0x5ccd578
        private void UpdateChestState(float delta)
        {
            if (CurrentChestOpenTime >= TotalChestOpenTime)
            {
                ChestShow = false;
                ChestOpened = true;
                WinScore++;
                OnChestOpened?.Invoke();
            }
        }

        // PORTED_RVA: 0x5ccd638
        private void ShowChest()
        {
            ChestShow = true;
            OnChestShow?.Invoke();
        }

        // PORTED_RVA: 0x5ccd4e8
        private void UpdateChestPosition(float delta)
        {
            ChestOpening = IsInFloater(CurrentChestPosition);
            CurrentChestOpenTime = Mathf.Clamp(CurrentChestOpenTime + (ChestOpening ? delta : -delta), 0f, TotalChestOpenTime);
        }

        // PORTED_RVA: 0x5ccd4e0
        private bool ChestShown()
        {
            return ChestShow;
        }

        // PORTED_RVA: 0x5ccd5bc
        private bool CheckShowChest()
        {
            return (TotalTime >= _showTime || CurrentFishHealth <= _showHealth) && !ChestOpened;
        }
    }
}
