// PORTED_CLASS: Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.States.EffectsDialogActivePerkController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.PlayerPerks.Views;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.States
{
	public class EffectsDialogActivePerkController : ControllerBase
	{
		[Space]
		public GameObject Root;
		[Space]
		public Image Icon;
		public Image IconBackground;
		public RectTransform IconTransform;
		public Image Background;
		public Image ActiveIcon;
		public Image LockedIcon;
		[Space]
		public CanvasGroup Group;
		[Space]
		public CustomText Caption;
		public CustomText Description;
		[Space]
		public Button Button;
		private Color32 _activeColor = new Color32(0xff, 0xff, 0xff, 0x32);
		private Color32 _defaultColor = new Color32(0, 0, 0, 0x32);
		private PlayerPerkView _view;
		private GameManager _manager;
		private bool _initialized;
		private Selection<string> _selection;

		// PORTED_RVA: 0x4ee12b8
		public void Init(GameManager manager, PlayerPerkView view, Selection<string> selection)
		{
			_view = view;
			_manager = manager;
			_selection = selection;
			_selection.Selected += OnSelected;
			Icon.sprite = _manager.LoadManager.GetSprite(_view.Icon);
			IconBackground.SetPreparedColor(_view.BackgroundColor);
			Button.onClick.AddListener(OnPerkClick);
			Root.SetSafeActive(true);
			_initialized = true;
		}

		// PORTED_RVA: 0x4ee4494
		private void OnSelected(Selection<string> self, string olditem, string newitem)
		{
			if (olditem == newitem)
			{
				return;
			}
			bool isSelected = newitem == _view.Id;
			ActiveIcon.enabled = isSelected;
			Color color = isSelected ? _activeColor : _defaultColor;
			if (Background != null)
			{
				Background.color = color;
			}
		}

		// PORTED_RVA: 0x4ee1898
		public void UpdatePerk()
		{
			if (!_initialized)
			{
				return;
			}
			Caption.text = LocalizationManager.GetTermTranslation(_view.Caption);
			PlayerPerk perk = _manager.Player.Perks[_view.Id];
			int gradeIndex = perk.CurrentGradeIndex;
			int maxGrade = perk.Description.Grades.Count - 1;
			LockedIcon.enabled = gradeIndex != maxGrade;
			Group.interactable = gradeIndex == maxGrade;
			Group.alpha = gradeIndex != maxGrade ? 0.5f : 1f;
			string descrTerm;
			object[] descrAmounts;
			if (_view.Grades.TryGetValue(gradeIndex.ToString(), out PlayerPerkGradeView gradeView))
			{
				descrTerm = gradeView.Description;
				descrAmounts = gradeView.DescriptionAmounts;
			}
			else
			{
				descrTerm = _view.Description;
				descrAmounts = _view.DescriptionAmounts;
			}
			Description.text = string.Format(LocalizationManager.GetTermTranslation(descrTerm), descrAmounts);
		}

		// PORTED_RVA: 0x4ee4554
		public void OnPerkClick()
		{
			_selection.Item = _view.Id;
		}

		// PORTED_RVA: 0x4ee45b0
		public override void Dispose()
		{
			_initialized = false;
			if (_selection != null)
			{
				_selection.Selected -= OnSelected;
			}
			Button.onClick.RemoveListener(OnPerkClick);
			if (Root.activeSelf)
			{
				Root.SetActive(false);
			}
		}

		// PORTED_RVA: 0x4ee46cc
		public EffectsDialogActivePerkController()
		{
		}
	}
}
