// PORTED_CLASS: Assets.Core.Game.Dialogs.PlayerPerks.NewSkinReceivedNotify
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.PlayerPerks
{
	public class NewSkinReceivedNotify : ModalDialogController
	{
		[Space]
		public Image Icon;
		public CustomText Caption;
		public Material CombineSpriteMaterial;
		public Material StandardMaterial;
		public Color StandardCaptionColor;
		private Coroutine _coroutine;

		// PORTED_RVA: 0x4ed9e00
		public override bool BlockingDpad => false;

		// PORTED_RVA: 0x4ed9e08
		public override bool IsDecorativeNotification => true;

		// PORTED_RVA: 0x4ed9e10
		protected override string AppearAnimation => "RewardNotify_Show";

		// PORTED_RVA: 0x4ed9e50
		protected override string HideAnimation => "RewardNotify_Hide";

		// PORTED_RVA: 0x4ed9e90
		protected override void OnSetupParams()
		{
			base.OnSetupParams();
			string spriteId = GetParam<string>("sprite");
			string captionTerm = GetParam<string>("caption_term");
			Color32 color = GetParam<Color32>("caption_color", StandardCaptionColor);
			SetView(captionTerm, spriteId, (Color)color);
		}

		// PORTED_RVA: 0x4eda18c
		protected override void OnShow()
		{
			base.OnShow();
			IsFastClose = false;
			_coroutine = StartCoroutine(HideProcess());
		}

		// PORTED_RVA: 0x4eda024
		private void SetView(string captionTerm, string spriteId, Color? captionColor = null)
		{
			Caption.text = LocalizationManager.GetTermTranslation(captionTerm);
			Caption.color = captionColor ?? StandardCaptionColor;
			Icon.sprite = _manager.LoadManager.GetSprite(spriteId);
			Icon.SetNativeSize();
		}

		// PORTED_RVA: 0x4eda1cc
		private IEnumerator HideProcess()
		{
			yield return new WaitForSeconds(3f);
			Hide();
		}

		// PORTED_RVA: 0x4eda260
		protected override void OnHide()
		{
			DisposeCoroutine();
			base.OnHide();
		}

		// PORTED_RVA: 0x4eda27c
		private void DisposeCoroutine()
		{
			if (_coroutine != null)
			{
				StopCoroutine(_coroutine);
				_coroutine = null;
			}
		}

		// PORTED_RVA: 0x4eda2ac
		protected override void OnNativeReturn()
		{
		}

		// PORTED_RVA: 0x4eda2b0
		protected override IAwaiter<(bool, object)> GetResult()
		{
			return CompletedAwaiter.Default<(bool, object)>();
		}

		// PORTED_RVA: 0x4eda344
		public NewSkinReceivedNotify()
		{
		}
	}
}
