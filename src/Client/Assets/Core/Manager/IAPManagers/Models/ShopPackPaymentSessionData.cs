// PORTED_CLASS: Assets.Core.Manager.IAPManagers.Models.ShopPackPaymentSessionData
namespace Assets.Core.Manager.IAPManagers.Models
{
    public class ShopPackPaymentSessionData : global::Assets.Core.Manager.IAPManagers.Models.IPaymentSessionData
    {
        private readonly global::Assets.Core.Models.Shop.Model.IShopPackModel _shopPackModel;

        // PORTED_RVA: 0x58638b8
        public global::System.Collections.Generic.IDictionary<string, string> Payload { get; } = new global::System.Collections.Generic.Dictionary<string, string>();

        // PORTED_RVA: 0x58638c0
        public ShopPackPaymentSessionData(global::Assets.Core.Models.Shop.Model.IShopPackModel shopPackModel, string buildingId = "", string destinationTagName = "", long destinationTagIndex = -1L)
        {
            _shopPackModel = shopPackModel;
            global::Assets.Core.Manager.IAPManagers.Models.TransactionPayloadConverter.FillPayload(Payload, _shopPackModel, buildingId, destinationTagName, destinationTagIndex);
        }

        // PORTED_RVA: 0x5863994
        public ShopPackPaymentSessionData(global::Assets.Core.Models.Shop.Model.IShopPackModel shopPackModel, global::Assets.Core.Manager.GameManager manager, string buildingId = "", string destinationTagName = "", long destinationTagIndex = -1L)
            : this(shopPackModel, buildingId, destinationTagName, destinationTagIndex)
        {
            FillSelectedRewardWithChoicePayload(manager);
        }

        // PORTED_RVA: 0x5863dc4
        public global::System.ValueTuple<string, string> GetDescriptionIdAndName()
        {
            return new global::System.ValueTuple<string, string>(_shopPackModel.Id, _shopPackModel.Description.Name);
        }

        // PORTED_RVA: 0x58639c8
        private void FillSelectedRewardWithChoicePayload(global::Assets.Core.Manager.GameManager manager)
        {
            if (manager == null || _shopPackModel == null)
            {
                return;
            }

            global::System.Collections.Generic.List<global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo> rewardInfos = global::UnityEngine.Pool.CollectionPool<global::System.Collections.Generic.List<global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo>, global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo>.Get();
            try
            {
                GetRewardInfos(manager, rewardInfos);
                global::System.Collections.Generic.HashSet<string> processedUids = new global::System.Collections.Generic.HashSet<string>();
                foreach (global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo rewardInfo in rewardInfos)
                {
                    if (!global::Assets.Core.Game.Shop.RewardInfo.RewardWithChoiceRewardInfo.TryGetRewardWithChoice(rewardInfo, out global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardWithChoiceReward reward))
                    {
                        continue;
                    }

                    if (string.IsNullOrEmpty(reward.Uid) || !processedUids.Add(reward.Uid))
                    {
                        continue;
                    }

                    string selectedOptionId = manager.Player.RewardsWithChoice.GetSelectedOptionId(reward);
                    if (!string.IsNullOrEmpty(selectedOptionId) && ShouldSendSelectedOptionToServer(manager, reward, selectedOptionId))
                    {
                        Payload[global::Models.Model.RewardWithChoice.RewardWithChoiceHelper.GetSelectedOptionKey(reward.Uid)] = selectedOptionId;
                    }
                }
            }
            finally
            {
                global::UnityEngine.Pool.CollectionPool<global::System.Collections.Generic.List<global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo>, global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo>.Release(rewardInfos);
            }
        }

        // PORTED_RVA: 0x5863f10
        private void GetRewardInfos(global::Assets.Core.Manager.GameManager manager, global::System.Collections.Generic.List<global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo> rewardInfos)
        {
            if (!(_shopPackModel.Description is global::Assets.Core.Game.Shop.Views.Packs.ShopPackViewDescription shopPackViewDescription))
            {
                return;
            }

            global::Assets.Core.Models.Arguments.Arguments arguments = new global::Assets.Core.Models.Arguments.Arguments();
            arguments.AddString("pack_id", shopPackViewDescription.Id);
            global::Assets.Core.Game.Shop.Views.Packs.ShowRewards.IShopPackShowRewardViewDescription showRewardViewDescription = shopPackViewDescription.ShowRewardViewDescription;
            if (showRewardViewDescription != null)
            {
                global::Assets.Core.Game.Shop.RewardInfo.IRewardInfo rewardInfo = showRewardViewDescription.GetRewardInfo(manager, arguments);
                if (rewardInfo != null)
                {
                    rewardInfos.AddRange(global::RewardInfoCalculator.GetInfo(rewardInfo, false));
                    return;
                }
            }

            global::Assets.Core.Game.Shop.Views.Payment.PaymentDescription paymentDescription = shopPackViewDescription.PaymentDescription;
            if (paymentDescription == null)
            {
                return;
            }

            global::Assets.Core.Game.Shop.Payment.IPayment payment = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Game.Shop.Payment.IPayment>(paymentDescription.Type, manager, paymentDescription);
            if (payment == null)
            {
                return;
            }

            try
            {
                global::Assets.Core.Game.Shop.RewardInfo.IRewardInfo rewardInfo = payment.GetRewardInfo();
                if (rewardInfo != null)
                {
                    rewardInfos.AddRange(global::RewardInfoCalculator.GetInfo(rewardInfo, false));
                }
            }
            finally
            {
                payment.Dispose();
            }
        }

        // PORTED_RVA: 0x58643cc
        private static bool ShouldSendSelectedOptionToServer(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardWithChoiceReward reward, string selectedOptionId)
        {
            if (manager == null || reward == null || string.IsNullOrEmpty(selectedOptionId))
            {
                return false;
            }

            if (!reward.TryGetTemplate(manager.References, out global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardWithChoiceTemplateDescription template))
            {
                return false;
            }

            if (!template.TryGetOption(selectedOptionId, out global::Assets.Core.Models.DomainSpecificLanguage.Reward.RewardWithChoiceOptionDescription option))
            {
                return false;
            }

            return option.HasServerReward;
        }
    }
}
