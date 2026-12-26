// PORTED_CLASS: Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.States.PlayerBuffViewProvider.PlayerItemPerkBuffViewProvider
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Effect;
using Assets.Core.Models.Entity;
using Assets.Core.Models.PlayerPerks.Views;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.States.PlayerBuffViewProvider
{
	public class PlayerItemPerkBuffViewProvider : IPlayerBuffViewProvider
	{
		private readonly ITimeEffect _effect;

		public string Caption
		{
			// PORTED_RVA: 0x4ee5a70
			get;
		}

		public string Description
		{
			// PORTED_RVA: 0x4ee5a78
			get;
		}

		public string LocalizedDescription
		{
			// PORTED_RVA: 0x4ee5a80
			get;
		}

		public string Icon
		{
			// PORTED_RVA: 0x4ee5a88
			get;
		}

		// PORTED_RVA: 0x4ee5a90
		public bool ShowArrow => false;

		// PORTED_RVA: 0x4ee3b00
		public PlayerItemPerkBuffViewProvider(GameManager gameManager, PlayerPerkView view, int grade, ITimeEffect effect)
		{
			_effect = effect;
			PerkDescriptionHelper.GetTexts(view, grade, out string caption, out string description, out object[] amounts);
			Caption = caption;
			Description = description;
			Icon = view.Icon;
			string translated = LocalizationManager.GetTermTranslation(Description);
			object[] resolvedAmounts = PerkDescriptionHelper.ResolveAmounts(amounts, gameManager.Player);
			if (resolvedAmounts.Length != 0)
			{
				translated = string.Format(translated, resolvedAmounts);
			}
			LocalizedDescription = translated;
		}

		// PORTED_RVA: 0x4ee5a98
		public double RestTime()
		{
			return Math.Max(0f, _effect.Duration - _effect.Progress);
		}

		// PORTED_RVA: 0x4ee5be8
		public bool Check(IEntity player, IArguments arguments)
		{
			return !_effect.IsOver && RestTime() > 0.0;
		}
	}
}
