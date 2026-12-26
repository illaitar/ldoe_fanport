// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardWithChoiceReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public sealed class RewardWithChoiceReward : Reward
    {
        // PORTED_RVA: 0x471a344
        public string TemplateId { get; }

        // PORTED_RVA: 0x471a34c
        public string Uid { get; }

        // PORTED_RVA: 0x471a354
        public RewardWithChoiceReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            TemplateId = descrNode.GetString("template_id", "");
            Uid = descrNode.GetString("uid", "");
        }

        // PORTED_RVA: 0x471a420
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            RewardsWithChoiceModel model = entity.Context.Player.RewardsWithChoice;
            if (!model.TryPrepareClaim(this, arguments, out RewardWithChoiceOptionDescription option, out IRewardResult errorResult))
            {
                return errorResult;
            }

            IRewardResult result = option.Reward.Award(entity, arguments);
            model.CompleteClaim(Uid, result);
            return result;
        }

        // PORTED_RVA: 0x471a4f8
        // PORTED_RVA: 0x471afac
        // PORTED_RVA: 0x471b3c4
        protected override async IAwaiter<IRewardResult> OnAwardAsync(IEntity entity, IArguments arguments = null)
        {
            return await entity.Context.Player.RewardsWithChoice.ClaimAsync(this, entity, arguments);
        }

        // PORTED_RVA: 0x471a5f4
        public bool TryGetTemplate(References references, out RewardWithChoiceTemplateDescription template)
        {
            return references.RewardWithChoiceTemplates.TryGetValue(TemplateId, out template);
        }

        // PORTED_RVA: 0x471a660
        public bool TryGetSelectedReward(IPlayer player, out IReward reward)
        {
            reward = null;
            if (player.RewardsWithChoice.GetOrCreateRewardState(this, out RewardWithChoiceState state)
                && !string.IsNullOrEmpty(state.SelectedOptionId)
                && TryGetTemplate(player.References, out RewardWithChoiceTemplateDescription template)
                && template.Version == state.Version
                && template.TryGetOption(state.SelectedOptionId, out RewardWithChoiceOptionDescription option))
            {
                reward = option.Reward;
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x471a82c
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            bool valid = true;
            if (string.IsNullOrEmpty(TemplateId))
            {
                logFunc(this, "'template_id' field is empty");
                valid = false;
            }

            if (string.IsNullOrEmpty(Uid))
            {
                logFunc(this, "'uid' field is empty");
                return false;
            }

            if (!valid)
            {
                return false;
            }

            if (!references.RewardWithChoiceTemplates.TryGetValue(TemplateId, out RewardWithChoiceTemplateDescription template))
            {
                logFunc(this, "Reward with choice template '" + TemplateId + "' doesn't exist");
                return false;
            }

            if (template.Options.Count == 0)
            {
                logFunc(this, "Reward with choice template '" + TemplateId + "' doesn't contain options");
                return false;
            }

            HashSet<string> ids = new HashSet<string>();
            foreach (RewardWithChoiceOptionDescription option in template.Options)
            {
                if (string.IsNullOrEmpty(option.Id))
                {
                    logFunc(this, "Reward with choice template '" + TemplateId + "' contains option with empty id");
                    valid = false;
                    continue;
                }

                if (!ids.Add(option.Id))
                {
                    logFunc(this, "Reward with choice template '" + TemplateId + "' contains duplicate option id '" + option.Id + "'");
                    valid = false;
                }

                if (option.Reward is Reward reward)
                {
                    valid &= reward.Validate(references, logFunc, new Dictionary<string, object>(args));
                }
            }

            return valid;
        }
    }
}
