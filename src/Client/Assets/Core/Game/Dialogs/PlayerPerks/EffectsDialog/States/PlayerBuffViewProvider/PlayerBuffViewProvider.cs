// PORTED_CLASS: Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.States.PlayerBuffViewProvider.PlayerBuffViewProvider
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.PlayerPerks.Views;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.States.PlayerBuffViewProvider
{
	public class PlayerBuffViewProvider : IPlayerBuffViewProvider
	{
		private readonly GameManager _gameManager;
		private readonly PlayerBuffView _buffView;

		public string Caption
		{
			// PORTED_RVA: 0x4ee5720
			get;
		}

		public string Description
		{
			// PORTED_RVA: 0x4ee5728
			get;
		}

		public string LocalizedDescription
		{
			// PORTED_RVA: 0x4ee5730
			get;
		}

		public string Icon
		{
			// PORTED_RVA: 0x4ee5738
			get;
		}

		public bool ShowArrow
		{
			// PORTED_RVA: 0x4ee5740
			get;
		}

		// PORTED_RVA: 0x4ee37a4
		public PlayerBuffViewProvider(GameManager gameManager, PlayerBuffView buffView)
		{
			_gameManager = gameManager;
			_buffView = buffView;
			Caption = buffView.Caption;
			Description = buffView.Description;
			LocalizedDescription = LocalizationManager.GetTermTranslation(Description);
			Icon = buffView.Icon;
			ShowArrow = buffView.ShowArrow;
		}

		// PORTED_RVA: 0x4ee5748
		public double RestTime()
		{
			if (string.IsNullOrEmpty(_buffView.AmountId))
			{
				return 0.0;
			}
			return Math.Max(0, (int)_gameManager.References.Amounts[_buffView.AmountId].Amount.Generate(_gameManager.Player));
		}

		// PORTED_RVA: 0x4ee5900
		public bool Check(IEntity player, IArguments arguments)
		{
			return _gameManager.References.Requirements[_buffView.RequirementId].Requirement.Check(player, arguments);
		}
	}
}
