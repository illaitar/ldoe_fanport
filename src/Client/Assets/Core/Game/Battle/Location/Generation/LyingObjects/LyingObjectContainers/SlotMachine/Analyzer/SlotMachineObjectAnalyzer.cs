// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.Analyzer.SlotMachineObjectAnalyzer
using System;
using Assets.Core.Game.Battle.Gui.SlotMachine;
using Assets.Core.Manager;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.Analyzer
{
    public class SlotMachineObjectAnalyzer
    {
        private readonly MockSlotMachineObjectContainer _mockContainer;
        private readonly SlotMachineViewModel _viewModel;

        // PORTED_RVA: 0x4af9e04
        public SlotMachineObjectAnalyzer(GameManager manger)
        {
            _mockContainer = new MockSlotMachineObjectContainer();
            _viewModel = new SlotMachineViewModel(manger.Player.Context, "slot_machine");
            _viewModel.Init(_mockContainer);
        }

        // PORTED_RVA: 0x4af9f04
        public ValueTuple<int, int, int, int, int, double> GetResult()
        {
            return new ValueTuple<int, int, int, int, int, double>(
                _viewModel.GetBet(),
                _mockContainer.SpinsAmount,
                _mockContainer.ComboAmount,
                _mockContainer.RewardAmount,
                _mockContainer.SuperGameAmount,
                _viewModel.CoinsResource.GetAmount());
        }

        // PORTED_RVA: 0x4afa02c
        public void ComputeSpins(int startCoins, int bet, int spinsCount)
        {
            _viewModel.CoinsResource.SetAmount(startCoins);
            _viewModel.SuperGameAttemptsResource.SetAmount(0.0);
            _viewModel.TryToSetBet(bet);
            if (_viewModel.IsAutoSpin)
            {
                _viewModel.AutoSpin();
            }
            for (int i = 0; i < spinsCount; i++)
            {
                if (!_viewModel.CheckPrice())
                {
                    return;
                }
                _viewModel.Spin();
            }
        }

        // PORTED_RVA: 0x4afa1d8
        public void CollectAllAvailableSpins(int startCoins, int bet)
        {
            _viewModel.CoinsResource.SetAmount(startCoins);
            _viewModel.SuperGameAttemptsResource.SetAmount(0.0);
            _viewModel.TryToSetBet(bet);
            if (_viewModel.IsAutoSpin)
            {
                _viewModel.AutoSpin();
            }
            int limit = 10000000;
            while (_viewModel.CheckPrice() && limit-- > 0)
            {
                _viewModel.Spin();
            }
        }
    }
}
