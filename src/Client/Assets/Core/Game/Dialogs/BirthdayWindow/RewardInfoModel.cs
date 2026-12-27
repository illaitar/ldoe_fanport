// PORTED_CLASS: Assets.Core.Game.Dialogs.BirthdayWindow.RewardInfoModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Linq;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Dialogs.BirthdayWindow
{
    public sealed class RewardInfoModel : IRewardInfoModel
    {
        private readonly IReward _reward;
        private readonly PlayerStorageModel _storageModel;
        private readonly SingleRewardInfoSerializer _infoSerializer;
        private readonly GameManager _manager;

        public string Id
        {
            // PORTED_RVA: 0x52a81e4
            get;
        }

        public int Index
        {
            // PORTED_RVA: 0x52a81ec
            get;
        }

        public bool Claimed
        {
            // PORTED_RVA: 0x52a81f4
            get;
            // PORTED_RVA: 0x52a81fc
            private set;
        }

        public SingleRewardInfo RewardInfo
        {
            // PORTED_RVA: 0x52a8204
            get;
            // PORTED_RVA: 0x52a820c
            private set;
        }

        // PORTED_RVA: 0x52a0b28
        public RewardInfoModel(string id, int index, IReward reward, PlayerStorageModel storageModel, SingleRewardInfoSerializer infoSerializer, GameManager manager)
        {
            _manager = manager;
            _reward = reward;
            _storageModel = storageModel;
            _infoSerializer = infoSerializer;
            Id = id;
            Index = index;
            Claimed = storageModel.PropertiesNode.GetBool(Id + "_claimed", false);
            if (storageModel.PropertiesNode.ContainsKey(Id + "_reward_info"))
            {
                RewardInfo = _infoSerializer.GetFromSave(Id + "_reward_info");
            }
            else
            {
                ResetInfo(_manager);
            }
        }

        // PORTED_RVA: 0x52a83a8
        public void ClaimReward(IEntity entity, IArguments arguments)
        {
            arguments.Set("ignore_node", Id + "_reward_info");
            _reward.Award(entity, arguments);
            Claimed = true;
            _storageModel.SetProperty(Id + "_claimed", true);
        }

        // PORTED_RVA: 0x52a8214
        public void ResetInfo(GameManager manager, IArguments arguments = default)
        {
            arguments?.Set("ignore_node", Id + "_reward_info");
            SingleRewardInfo info = _reward.GetInfo(manager, arguments).FirstOrDefault();
            _infoSerializer.SerializeInfo(Id + "_reward_info", info);
            RewardInfo = info;
        }

        // PORTED_RVA: 0x52a8598
        public void ResetClaimed(IArguments arguments = default)
        {
            Claimed = false;
            _storageModel.SetProperty(Id + "_claimed", Claimed);
            _storageModel.SetProperty(Id + "_previous_reward", RewardInfo.Id);
            ResetInfo(_manager, arguments);
        }
    }
}
