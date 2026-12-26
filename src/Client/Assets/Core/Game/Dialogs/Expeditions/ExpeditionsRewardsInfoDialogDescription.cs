// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.ExpeditionsRewardsInfoDialogDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class ExpeditionsRewardsInfoDialogDescription : Description
    {
        public string Label { get; }
        public string CharacterSpeechTerm { get; }
        public string TimerLabel { get; }
        public string TipsTerm { get; }
        public IReward TakeButtonReward { get; }

        // PORTED_RVA: 0x518d280
        public ExpeditionsRewardsInfoDialogDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Label = descrNode.GetString("label", "");
            CharacterSpeechTerm = descrNode.GetString("character_speech_term", "");
            TimerLabel = descrNode.GetString("timer_label", "");
            TipsTerm = descrNode.GetString("tips_term", "");
            IDictionary<string, object> takeBtnRewardNode = descrNode.TryGetNode("take_button_reward");
            TakeButtonReward = FactoryManager.Factory.Build<IReward>(takeBtnRewardNode.GetString("type", ""), takeBtnRewardNode);
        }
    }
}
