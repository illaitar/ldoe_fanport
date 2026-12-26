// PORTED_CLASS: Assets.Core.Models.Users.RewardsWithChoiceModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Framework.Legacy.Core.Awaiter;
using Models.Extensions;

namespace Assets.Core.Models.Users
{
    public sealed class RewardsWithChoiceModel : IModel, ISerializableObject
    {
        private readonly IPlayer _player;

        // PORTED_RVA: 0x5fa4df0
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5fa4df8
        public SerializedDictionary<RewardWithChoiceStateData> Rewards { get; }

        // PORTED_RVA: 0x5f97d08
        public RewardsWithChoiceModel(IPlayer player, IDictionary<string, object> initNode)
        {
            _player = player;
            Rewards = new SerializedDictionary<RewardWithChoiceStateData>(CheckRewardIsDefault);
            if (initNode == null)
            {
                return;
            }
            foreach (KeyValuePair<string, object> pair in initNode)
            {
                if (pair.Value is IDictionary<string, object> rewardNode)
                {
                    Rewards[pair.Key] = new RewardWithChoiceStateData(pair.Key, rewardNode);
                }
            }
        }

        // PORTED_RVA: 0x5fa4e00
        public bool GetOrCreateRewardState(RewardWithChoiceReward reward, out RewardWithChoiceStateData rewardState)
        {
            if (Rewards.TryGetValue(reward.Uid, out rewardState))
            {
                return true;
            }
            return TryRegisterReward(reward, out rewardState);
        }

        // PORTED_RVA: 0x5fa4fd0
        public string GetSelectedOptionId(RewardWithChoiceReward reward)
        {
            if (Rewards.TryGetValue(reward.Uid, out RewardWithChoiceStateData rewardState) || TryRegisterReward(reward, out rewardState))
            {
                return rewardState.SelectedOptionId;
            }
            return string.Empty;
        }

        // PORTED_RVA: 0x5fa507c
        public bool SetSelectedOption(RewardWithChoiceReward reward, string optionId)
        {
            if (!TryRegisterReward(reward, out RewardWithChoiceStateData rewardState))
            {
                return false;
            }
            if (!TryRefreshTemplate(rewardState, out RewardWithChoiceTemplateDescription template))
            {
                return false;
            }
            if (string.IsNullOrEmpty(optionId))
            {
                return false;
            }
            if (!template.TryGetOption(optionId, out _))
            {
                return false;
            }
            if (rewardState.SetSelected(optionId))
            {
                MarkChanged();
            }
            return true;
        }

        // PORTED_RVA: 0x5fa532c
        public bool ResetSelectedOption(RewardWithChoiceReward reward)
        {
            if (!TryRegisterReward(reward, out RewardWithChoiceStateData rewardState))
            {
                return false;
            }
            bool changed = rewardState.ResetSelectedOption();
            if (changed)
            {
                MarkChanged();
            }
            return changed;
        }

        // PORTED_RVA: 0x5fa5370
        public IRewardResult Claim(RewardWithChoiceReward reward, IEntity entity, IArguments arguments = default)
        {
            if (!TryPrepareClaim(reward, arguments, out RewardWithChoiceOptionDescription option, out IRewardResult immediateResult))
            {
                return immediateResult;
            }
            IRewardResult rewardResult = option.Reward.Award(entity, arguments);
            CompleteClaim(reward.Uid, rewardResult);
            return rewardResult;
        }

        // PORTED_RVA: 0x5fa56ec
        // PORTED_RVA: 0x5fa5c10
        // PORTED_RVA: 0x5fa605c
        public async IAwaiter<IRewardResult> ClaimAsync(RewardWithChoiceReward reward, IEntity entity, IArguments arguments = default)
        {
            if (!TryPrepareClaim(reward, arguments, out RewardWithChoiceOptionDescription option, out IRewardResult immediateResult))
            {
                return immediateResult;
            }
            IRewardResult rewardResult = await option.Reward.AwardAsync(entity, arguments);
            CompleteClaim(reward.Uid, rewardResult);
            return rewardResult;
        }

        // PORTED_RVA: 0x5fa5808
        public void ResetReward(string rewardUid)
        {
            if (Rewards.Remove(rewardUid))
            {
                MarkChanged();
            }
        }

        // PORTED_RVA: 0x5fa5488
        private bool TryPrepareClaim(RewardWithChoiceReward reward, IArguments arguments, out RewardWithChoiceOptionDescription option, out IRewardResult immediateResult)
        {
            option = null;
            immediateResult = null;
            if (!TryRegisterReward(reward, out RewardWithChoiceStateData rewardState) || !TryRefreshTemplate(rewardState, out RewardWithChoiceTemplateDescription template))
            {
                immediateResult = BuildFailResult();
                return false;
            }
            string selectedOptionId = GetSelectedOptionIdForClaim(reward, rewardState, arguments);
            if (string.IsNullOrEmpty(selectedOptionId))
            {
                immediateResult = BuildFailResult();
                return false;
            }
            if (!template.TryGetOption(selectedOptionId, out option))
            {
                if (rewardState.ResetSelectedOption())
                {
                    MarkChanged();
                }
                immediateResult = BuildFailResult();
                return false;
            }
            return true;
        }

        // PORTED_RVA: 0x5fa591c
        private static string GetSelectedOptionIdForClaim(RewardWithChoiceReward reward, RewardWithChoiceStateData rewardState, IArguments arguments)
        {
            string selectedOptionId = null;
            if (arguments != null)
            {
                selectedOptionId = arguments.GetString(global::Models.Model.RewardWithChoice.RewardWithChoiceHelper.GetSelectedOptionKey(reward.Uid), string.Empty);
            }
            if (string.IsNullOrEmpty(selectedOptionId))
            {
                selectedOptionId = rewardState.SelectedOptionId;
            }
            return selectedOptionId;
        }

        // PORTED_RVA: 0x5fa4e94
        private bool TryRegisterReward(RewardWithChoiceReward reward, out RewardWithChoiceStateData rewardState)
        {
            if (reward != null && reward.TryGetTemplate(_player.Context.References, out RewardWithChoiceTemplateDescription template))
            {
                rewardState = RegisterReward(reward.Uid, reward.TemplateId, template.Version);
                return true;
            }
            rewardState = null;
            return false;
        }

        // PORTED_RVA: 0x5fa5a20
        private RewardWithChoiceStateData RegisterReward(string rewardUid, string templateId, int version)
        {
            if (!Rewards.TryGetValue(rewardUid, out RewardWithChoiceStateData rewardState))
            {
                rewardState = new RewardWithChoiceStateData(rewardUid, templateId, version);
                Rewards[rewardUid] = rewardState;
                MarkChanged();
                return rewardState;
            }
            if (rewardState.ShouldResetTemplate(templateId, version))
            {
                rewardState.ResetTemplate(templateId, version);
                MarkChanged();
            }
            return rewardState;
        }

        // PORTED_RVA: 0x5fa5140
        private bool TryRefreshTemplate(RewardWithChoiceStateData rewardState, out RewardWithChoiceTemplateDescription template)
        {
            if (!_player.Context.References.RewardWithChoiceTemplates.TryGetValue(rewardState.TemplateId, out template))
            {
                return false;
            }
            if (rewardState.Version != template.Version)
            {
                rewardState.ResetTemplate(rewardState.TemplateId, template.Version);
                MarkChanged();
                return false;
            }
            return true;
        }

        // PORTED_RVA: 0x5fa5584
        private void CompleteClaim(string rewardUid, IRewardResult rewardResult)
        {
            if (rewardResult != null && rewardResult.Success.IsLeft)
            {
                return;
            }
            ResetReward(rewardUid);
        }

        // PORTED_RVA: 0x5fa5874
        private static IRewardResult BuildFailResult()
        {
            return new EmptyRewardResult("reward_with_choice", ValueExtensions.Consts.EmptyLeft);
        }

        // PORTED_RVA: 0x5fa5264
        private static void MarkChanged()
        {
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5fa5b48
        private static bool CheckRewardIsDefault(RewardWithChoiceStateData rewardWithChoiceStateData)
        {
            return rewardWithChoiceStateData.State == RewardWithChoiceState.Unselected;
        }

        // PORTED_RVA: 0x5fa5b64
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteValue(Rewards);
        }
    }
}
