// PORTED_CLASS: Assets.Core.Game.Dialogs.PlayerPerks.PerkSelectionButtonContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.PlayerPerks
{
	public class PerkSelectionButtonContainer : MonoBehaviour
	{
		[Space]
		public GameObject RootGo;
		public CanvasGroup CanvasGroup;
		[Space]
		public GameObject SelectionGo;
		public Image SelectionImage;
		[Space]
		public Image RibbonImage;
		public Image LeftRibbonImage;
		public Image RightRibbonImage;
		[Space]
		public Image StarImage;
		[Space]
		public TextMeshProUGUI Title;
		public TextMeshProUGUI Level;
		public TextMeshProUGUI Description;
		[Space]
		public Image Icon;
		[Space]
		public GameObject ActivePerkGo;
		[Space]
		public Animation Animation;
		[Space]
		public Button Button;

		// PORTED_RVA: 0x4eda6dc
		public void PlayAnimation()
		{
			Animation[Animation.clip.name].speed = 1f;
			Animation[Animation.clip.name].time = 0f;
			Animation.Play();
		}

		// PORTED_RVA: 0x4eda76c
		public void ResetAnimation()
		{
			Animation[Animation.clip.name].speed = -1f;
			Animation[Animation.clip.name].time = 0f;
			Animation.Play();
		}

		// PORTED_RVA: 0x4eda7fc
		public PerkSelectionButtonContainer()
		{
		}
	}
}
