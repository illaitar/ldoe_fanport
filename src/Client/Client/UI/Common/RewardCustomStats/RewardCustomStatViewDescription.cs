using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Client.UI.Common.RewardCustomStats
{
    public class RewardCustomStatViewDescription : Description
    {
        public string Icon { get; }
        public string Text { get; }
        public IAmount Value { get; }
        public IAmount OldValue { get; }
        public bool ShowOldValue { get; }

        public RewardCustomStatViewDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Icon = descrNode.GetString("icon");
            Text = descrNode.GetString("text");
            Value = BuildTypedDescription<IAmount>(descrNode.GetValue("value", (object)0));
            OldValue = BuildTypedDescription<IAmount>(descrNode.GetValue("old_value", (object)0));
            ShowOldValue = descrNode.GetBool("show_old_value");
        }
    }
}
