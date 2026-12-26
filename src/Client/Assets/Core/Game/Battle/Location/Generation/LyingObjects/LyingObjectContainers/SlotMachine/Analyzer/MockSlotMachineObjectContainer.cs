// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.Analyzer.MockSlotMachineObjectContainer
using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Gui.SlotMachine;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.Analyzer
{
    public class MockSlotMachineObjectContainer : ISlotMachineObjectContainer
    {
        // PORTED_RVA: 0x4af9934
        public event Action ShowNotify;

        // PORTED_RVA: 0x4af9a74
        public event Action SpinComplete;

        // PORTED_RVA: 0x4af9bb4
        public event Action SuperGameStart;

        // PORTED_RVA: 0x4af9cf4
        public int RewardAmount { get; private set; }

        // PORTED_RVA: 0x4af9d04
        public int SuperGameAmount { get; private set; }

        // PORTED_RVA: 0x4af9d14
        public int ComboAmount { get; private set; }

        // PORTED_RVA: 0x4af9d24
        public int SpinsAmount { get; private set; }

        // PORTED_RVA: 0x4af9d34
        public void Init(IViewContext viewContext)
        {
            RewardAmount = 0;
            SuperGameAmount = 0;
            ComboAmount = 0;
            SpinsAmount = 0;
        }

        // PORTED_RVA: 0x4af9d3c
        public void InitResource(string resourceId, double value)
        {
        }

        // PORTED_RVA: 0x4af9d40
        public void PlayHeaderStart()
        {
        }

        // PORTED_RVA: 0x4af9d44
        public void UpdateResource(string resourceId, double oldValue, double newValue)
        {
        }

        // PORTED_RVA: 0x4af9d48
        public void Spin(KeyValuePair<int, bool>[] values, bool auto, SlotGameResult slotGameResult)
        {
            SpinsAmount++;
            ShowNotify?.Invoke();
            SpinComplete?.Invoke();
        }

        // PORTED_RVA: 0x4af9d98
        public void SimpleReward(int amount)
        {
            RewardAmount += amount;
            ComboAmount++;
        }

        // PORTED_RVA: 0x4af9db4
        public void SuperGame()
        {
            SuperGameAmount++;
            SuperGameStart?.Invoke();
        }

        // PORTED_RVA: 0x4af9ddc
        public void Exit()
        {
        }

        // PORTED_RVA: 0x4af9de0
        public void ShowSuperGame(EntityContext context, SlotsMachineViewDescription slotsViewDescription, Action onSuperGameComplete)
        {
            onSuperGameComplete();
        }

        // PORTED_RVA: 0x4af9dfc
        public MockSlotMachineObjectContainer()
        {
        }
    }
}
