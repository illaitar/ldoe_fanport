// PORTED_CLASS: Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.States.PlayerBuffViewProvider.PlayerSyncBuffViewProvider
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Sync.Rating;
using I2.Loc;
using LdoeClient.Models;

namespace Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.States.PlayerBuffViewProvider
{
	public class PlayerSyncBuffViewProvider : IPlayerBuffViewProvider
	{
		private readonly GameManager _gameManager;
		private readonly BuffModel _buffModel;

		public string Caption
		{
			// PORTED_RVA: 0x4ee5cac
			get;
		}

		public string Description
		{
			// PORTED_RVA: 0x4ee5cb4
			get;
		}

		public string LocalizedDescription
		{
			// PORTED_RVA: 0x4ee5cbc
			get;
		}

		public string Icon
		{
			// PORTED_RVA: 0x4ee5cc4
			get;
		}

		public bool ShowArrow
		{
			// PORTED_RVA: 0x4ee5ccc
			get;
		}

		// PORTED_RVA: 0x4ee38b8
		public PlayerSyncBuffViewProvider(GameManager gameManager, BuffModel buffModel)
		{
			_gameManager = gameManager;
			_buffModel = buffModel;
			SyncBuffViewDescription syncBuffView = _gameManager.References.SyncBuffViewDescriptions[_buffModel.Id];
			Caption = syncBuffView.Name;
			Description = syncBuffView.Description;
			LocalizedDescription = string.Format(LocalizationManager.GetTermTranslation(Description), syncBuffView.Amounts[_buffModel.Level]);
			Icon = syncBuffView.Icon;
		}

		// PORTED_RVA: 0x4ee5cd4
		public double RestTime()
		{
			return (double)_buffModel.EndTs * 0.001 - _gameManager.TsNow.Now;
		}

		// PORTED_RVA: 0x4ee5db4
		public bool Check(IEntity player, IArguments arguments)
		{
			return true;
		}
	}
}
