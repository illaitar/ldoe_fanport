// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.IncrementTaskCounterReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.QuestsNew;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class IncrementTaskCounterReward : Reward
    {
        private readonly IAmount _amount;
        private readonly string _quest;
        private readonly string _task;
        private readonly bool _forceIncrement;

        // PORTED_RVA: 0x46f83e8
        public IncrementTaskCounterReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _quest = descrNode.GetString("quest", string.Empty);
            _task = descrNode.GetString("task", string.Empty);
            _forceIncrement = descrNode.GetBool("force_increment", false);
            _amount = BuildTyped<IAmount>(descrNode.GetValue("amount", 0));
        }

        // PORTED_RVA: 0x46f85e4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            QuestsCollection quests = entity.Get<QuestsCollection>("quests_new");
            if (quests.ActiveQuests.TryGetValue(_quest, out IQuest quest))
            {
                ICountableTask task = (ICountableTask)quest.Tasks[_task];
                bool force = task.ForceIncrement || _forceIncrement;
                int amount = (int)_amount.Generate(entity, arguments);
                task.IncrementTaskCounter(amount, force);
            }
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x46f8a24
        private void PrintDebug()
        {
            _ = string.IsNullOrEmpty(_quest) || string.IsNullOrEmpty(_task);
        }
    }
}
