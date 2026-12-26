// PORTED_CLASS: Assets.Core.Game.Dialogs.PlayerPerks.PerkSelectionButtonController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.PlayerPerks.Views;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.PlayerPerks
{
	public class PerkSelectionButtonController : ControllerBase
	{
		public PerkSelectionButtonContainer Container;
		private string _perkId;
		private GameManager _manager;
		private Selection<string> _selection;

		// PORTED_RVA: 0x4eda804
		public void Init(GameManager manager, Selection<string> selection)
		{
			if (InitedController)
			{
				return;
			}
			_manager = manager;
			_selection = selection;
			Container.RootGo.SetSafeActive(true);
			Attach();
			CallInited();
		}

		// PORTED_RVA: 0x4eda98c
		public void Enabled(bool isEnabled)
		{
			Container.CanvasGroup.interactable = isEnabled;
			Container.SelectionImage.enabled = isEnabled;
		}

		// PORTED_RVA: 0x4eda9e0
		public void Show(string perkId, float index)
		{
			_perkId = perkId;
			StopAllCoroutines();
			StartCoroutine(Animate(Container.Animation.clip.length * index / 3f));
		}

		// PORTED_RVA: 0x4edaa58
		private IEnumerator Animate(float delay)
		{
			Enabled(false);
			Container.ResetAnimation();
			yield return new WaitForSeconds(delay);
			_manager.SoundManager.PlaySound("sounds/interface/perk_plate");
			Container.PlayAnimation();
			DrawPerk();
			while (Container.Animation.isPlaying)
			{
				yield return new WaitForEndOfFrame();
			}
			Enabled(true);
		}

		// PORTED_RVA: 0x4edaafc
		private void DrawPerk()
		{
			PlayerPerkView view = GetPerkView();
			PlayerPerk perk = _manager.Player.Perks[view.Id];
			int gradeIndex = perk.CurrentGradeIndex;
			int gradesCount = perk.Description.Grades.Count;
			int nextGrade = gradeIndex + 1;
			Container.Level.enabled = gradesCount != 2;
			Container.StarImage.enabled = gradesCount == 2;
			if (gradesCount != 2)
			{
				string levelText = gradeIndex == gradesCount - 2
					? LocalizationManager.GetTermTranslation("ui_perk_cards_max_lvl_caption")
					: LocalizationManager.GetTermTranslation("ui_perk_cards_lvl_caption") + " {0}";
				Container.Level.text = string.Format(levelText, nextGrade);
			}
			Container.Description.text = GetDescriptionText(view, nextGrade);
			Color32 ribbonColor = view.RibbonColor;
			Container.RibbonImage.SetPreparedColor(ribbonColor);
			Color sideColor = Color.Lerp(ribbonColor, Color.black, 0.25f);
			Container.LeftRibbonImage.SetPreparedColor(sideColor);
			Container.RightRibbonImage.SetPreparedColor(sideColor);
			Container.Title.text = LocalizationManager.GetTermTranslation(view.Caption);
			Container.Icon.sprite = _manager.LoadManager.GetSprite(view.Icon);
			Container.Icon.SetNativeSize();
			Container.ActivePerkGo.SetSafeActive(view.IsActive);
		}

		// PORTED_RVA: 0x4edb030
		private PlayerPerkView GetPerkView()
		{
			return _manager.References.PlayerPerkViews.Perks[_perkId];
		}

		// PORTED_RVA: 0x4edb0a0
		private string GetDescriptionText(PlayerPerkView view, int nextGrade)
		{
			string descrTerm;
			object[] descrAmounts;
			if (view.Grades.TryGetValue(nextGrade.ToString(), out PlayerPerkGradeView gradeView))
			{
				descrTerm = gradeView.Description;
				descrAmounts = gradeView.DescriptionAmounts;
			}
			else
			{
				descrTerm = view.Description;
				descrAmounts = view.DescriptionAmounts;
			}
			return string.Format(LocalizationManager.GetTermTranslation(descrTerm), descrAmounts);
		}

		// PORTED_RVA: 0x4eda87c
		private void Attach()
		{
			_selection.Selected += OnItemSelected;
			Container.Button.onClick.AddListener(OnButtonClick);
		}

		// PORTED_RVA: 0x4edb1a0
		private void OnItemSelected(Selection<string> self, string olditem, string newitem)
		{
			Container.SelectionGo.SetSafeActive(newitem == _perkId);
		}

		// PORTED_RVA: 0x4edb1dc
		private void OnButtonClick()
		{
			_selection.Item = _perkId;
			_manager.SoundManager.PlaySound("sounds/interface/main_click");
		}

		// PORTED_RVA: 0x4edb260
		private void Detach()
		{
			_selection.Selected -= OnItemSelected;
			Container.Button.onClick.RemoveListener(OnButtonClick);
		}

		// PORTED_RVA: 0x4edb370
		public override void Dispose()
		{
			Container.RootGo.SetSafeActive(false);
			if (!InitedController)
			{
				return;
			}
			Detach();
			StopAllCoroutines();
			CallDisposed();
		}

		// PORTED_RVA: 0x4edb3c8
		public PerkSelectionButtonController()
		{
		}
	}
}
