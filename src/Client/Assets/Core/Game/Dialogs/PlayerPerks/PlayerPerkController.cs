// PORTED_CLASS: Assets.Core.Game.Dialogs.PlayerPerks.PlayerPerkController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.Tooltip;
using Assets.Core.Manager;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.PlayerPerks.Views;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.PlayerPerks
{
	public class PlayerPerkController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
	{
		[Space]
		public GameObject Root;
		public RectTransform Transform;
		[Space]
		public Image Icon;
		public Image Background;
		public RectTransform IconTransform;
		[Space]
		public CustomText Grade;
		public GameObject MaxGradeIcon;
		public GameObject GradeRoot;
		private Color _maxGradeColor = Color.green;
		private TooltipParams _tooltipParams;
		private PlayerPerkView _view;
		private GameManager _manager;
		private bool _initialized;

		// PORTED_RVA: 0x4ede700
		public void Init(GameManager manager, PlayerPerkView view)
		{
			_view = view;
			_manager = manager;
			Icon.sprite = _manager.LoadManager.GetSprite(_view.Icon);
			Icon.SetNativeSize();
			Background.SetPreparedColor(_view.BackgroundColor);
			_tooltipParams = new TooltipParams();
			Root.SetSafeActive(true);
			_initialized = true;
			UpdatePerk();
		}

		// PORTED_RVA: 0x4ede868
		public void UpdatePerk()
		{
			if (!_initialized)
			{
				return;
			}
			_tooltipParams.Caption = LocalizationManager.GetTermTranslation(_view.Caption);
			GradeRoot.SetSafeActive(true);
			PlayerPerk perk = _manager.Player.Perks[_view.Id];
			int gradeIndex = perk.CurrentGradeIndex;
			int maxGrade = perk.Description.Grades.Count - 1;
			bool isSingleMax = maxGrade == gradeIndex && gradeIndex == 1;
			MaxGradeIcon.SetSafeActive(isSingleMax);
			Grade.text = isSingleMax ? string.Empty : gradeIndex.ToString();
			Grade.color = maxGrade == gradeIndex ? _maxGradeColor : Color.white;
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
			_tooltipParams.Text = string.Format(LocalizationManager.GetTermTranslation(descrTerm), descrAmounts);
		}

		// PORTED_RVA: 0x4edeb64
		public void OnPointerDown(PointerEventData eventData)
		{
			_manager.ModelView.TooltipModelView.ShowTooltip(_tooltipParams.Caption, _tooltipParams.Text, Transform.position, Vector3.zero);
		}

		// PORTED_RVA: 0x4edec30
		public void OnPointerUp(PointerEventData eventData)
		{
			_manager.ModelView.TooltipModelView.HideTooltip();
		}

		// PORTED_RVA: 0x4edec5c
		public override void Dispose()
		{
			_initialized = false;
			if (Root.activeSelf)
			{
				Root.SetActive(false);
			}
		}

		// PORTED_RVA: 0x4edec74
		public PlayerPerkController()
		{
		}
	}
}
