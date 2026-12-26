// PORTED_CLASS: Assets.Core.Models.Users.VIP.VipWheelModel
using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Gui.SlotMachine;
using Assets.Core.Game.Battle.Gui.WheelOfFortune;
using Assets.Core.Manager;
using Assets.Core.Manager.ServerCommands;
using UnityEngine;

namespace Assets.Core.Models.Users.VIP
{
    public sealed class VipWheelModel
    {
        private readonly Player _player;
        private readonly Queue<(bool isServerReward, string reward, bool isBig, int resourceAmount)> _rewards = new Queue<(bool, string, bool, int)>();

        // PORTED_RVA: 0x5fad144
        public event Action ServerSpinCompleted;

        // PORTED_RVA: 0x5fad27c
        public int? CurrentSectorId { get; private set; }

        // PORTED_RVA: 0x5fad28c
        private bool HasReward => _rewards.Count > 0;

        // PORTED_RVA: 0x5faca80
        public VipWheelModel(Player player)
        {
            _player = player;
        }

        // PORTED_RVA: 0x5fad2dc
        public void ServerSpin(string vipWheelContentId)
        {
            if (!_player.ServerCommandModel.IsEmpty)
            {
                ServerSpinCompleted?.Invoke();
                return;
            }
            CurrentSectorId = null;
            SpinVipWheelCommand action = new SpinVipWheelCommand(_player, vipWheelContentId);
            _player.ServerCommandModel.AddAction(action);
        }

        // PORTED_RVA: 0x5fad490
        public void PutNewSpinResult(bool isServerReward, string reward, bool isBig, int resourceAmount)
        {
            _rewards.Enqueue((isServerReward, reward, isBig, resourceAmount));
        }

        // PORTED_RVA: 0x5fad55c
        public void Award(VipWheelOfFortuneViewDescription description)
        {
            if (!HasReward)
            {
                return;
            }
            (bool isServerReward, string reward, bool isBig, int resourceAmount) = _rewards.Dequeue();
            if (!isServerReward)
            {
                var randomModel = _player.RandomModels[description.RandomId];
                (Dictionary<int, int> variantWeights, int totalWeight) = description.VariantsDescription.GetVariantsWeights(_player, _player.Context.Arguments);
                float targetWeight = randomModel.FromRange(Mathf.Epsilon, totalWeight, true);
                CurrentSectorId = SlotsMachineVariantsDescription.GetVariantIdByTarget(targetWeight, variantWeights);
                if (!CurrentSectorId.HasValue)
                {
                    return;
                }
                string rewardId = description.VariantsDescription.Variants[CurrentSectorId.Value].RewardId;
                _player.References.Rewards[rewardId].Reward.Award(_player, _player.Context.Arguments);
                CryptoManager.LastChangeTs++;
                CryptoManager.SetDirty();
                CryptoManager.SetForcedSave();
                return;
            }
            VipWheelOfFortuneServerVariantsDescription serverVariants = description.ServerVariants;
            (VipWheelOfFortuneServerVariantsSectorDescription big, VipWheelOfFortuneServerVariantsSectorDescription small) = reward switch
            {
                "coins" => (serverVariants.BigCoinsSector, serverVariants.SmallCoinsSector),
                "auto_tokens" => (serverVariants.BigAutoTokensSector, serverVariants.SmallAutoTokensSector),
                _ => throw new ArgumentOutOfRangeException()
            };
            VipWheelOfFortuneServerVariantsSectorDescription sector = isBig ? big : small;
            string serverRewardId = sector.RewardId;
            CurrentSectorId = sector.SectorId;
            _player.Context.AnalyticsManager.VipWheelSpin(reward, resourceAmount);
            _player.References.Rewards[serverRewardId].Reward.Award(_player, _player.Context.Arguments);
        }

        // PORTED_RVA: 0x5fad474
        public void ServerSpinComplete()
        {
            ServerSpinCompleted?.Invoke();
        }
    }
}
