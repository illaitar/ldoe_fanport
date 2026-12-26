// PORTED_CLASS: Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.States.BuffInfoController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.States.PlayerBuffViewProvider;
using Assets.Core.Manager;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.States
{
	public class BuffInfoController : ControllerBase
	{
		[Space]
		public GameObject RootGo;
		[Space]
		public Image Icon;
		public Image ArrowImage;
		[Space]
		public CustomText CaptionLabel;
		public CustomText DescriptionLabel;
		public CustomText TimeLabel;
		private GameManager _manager;
		private IPlayerBuffViewProvider _viewProvider;
		private bool _isActive;

		// PORTED_RVA: 0x4ee24d4
		public void Init(GameManager manager, IPlayerBuffViewProvider viewProvider)
		{
			_isActive = true;
			_viewProvider = viewProvider;
			_manager = manager;
			Icon.sprite = _manager.LoadManager.GetSprite(_viewProvider.Icon);
			Icon.SetNativeSize();
			CaptionLabel.text = LocalizationManager.GetTermTranslation(_viewProvider.Caption);
			DescriptionLabel.text = _viewProvider.LocalizedDescription;
			ArrowImage.enabled = _viewProvider.ShowArrow;
			UpdateAmount();
			RootGo.SetSafeActive(true);
		}

		// PORTED_RVA: 0x4ee27c8
		public void UpdateAmount()
		{
			if (!_isActive)
			{
				return;
			}
			UpdateTimeInfo();
			if (!_viewProvider.Check(_manager.Player, null))
			{
				HideBuffInfo();
			}
		}

		// PORTED_RVA: 0x4ee28b4
		private void UpdateTimeInfo()
		{
			double restTime = _viewProvider.RestTime();
			string text = restTime > 0.0 ? TextHelper.ParsTime(restTime, false) : string.Empty;
			TimeLabel.text = text;
		}

		// PORTED_RVA: 0x4ee29cc
		private void HideBuffInfo()
		{
			RootGo.SetSafeActive(false);
			_isActive = false;
		}

		// PORTED_RVA: 0x4ee29f0
		public override void Dispose()
		{
			_isActive = false;
			_viewProvider = null;
			_manager = null;
			RootGo.SetSafeActive(false);
		}

		// PORTED_RVA: 0x4ee2a2c
		public BuffInfoController()
		{
		}
	}
}
