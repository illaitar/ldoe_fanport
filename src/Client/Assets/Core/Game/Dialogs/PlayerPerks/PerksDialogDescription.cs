// PORTED_CLASS: Assets.Core.Game.Dialogs.PlayerPerks.PerksDialogDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.PlayerPerks
{
	public class PerksDialogDescription : Description
	{
		public ILabel SelectedItem { get; }
		public IRequirement RerollRequirement { get; }
		public IReward OnShowReward { get; }

		// PORTED_RVA: 0x4ede5a8
		public PerksDialogDescription(IDictionary<string, object> descrNode)
			: base(string.Empty, descrNode)
		{
			SelectedItem = BuildTypedDescription<ILabel>(descrNode.TryGetNode("selected_item"));
			RerollRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("reroll_requirement"));
			OnShowReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("on_show_reward"));
		}
	}
}
