// PORTED_CLASS: Assets.Core.Game.Dialogs.Laboratory.TerminalSectorPerkController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Tween;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Laboratory
{
    public class TerminalSectorPerkController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        public enum PerkStateEnum
        {
            CurrentEmpty = 0,
            AnotherEmpty = 1,
            Filled = 2,
            Locked = 3,
        }

        private enum TooltipStateEnum
        {
            Empty = 0,
            ActivationRequested = 1,
            Shown = 2,
            DeactivationRequested = 3,
        }

        [SerializeField]
        private CustomText _indexText;
        [SerializeField]
        private CustomText _anotherIndexText;
        [SerializeField]
        private StateGroup _perkIconStateGroup;
        [SerializeField]
        private Image _perkIcon;
        [SerializeField]
        private Image _threatIcon;
        [SerializeField]
        private StateElementBase _threatIconState;
        [SerializeField]
        private TweenAnimation _selectionAnimation;
        [SerializeField]
        private StateElementBase _rarityState;
        [SerializeField]
        private Transform _tooltipPositionTransform;
        private GameManager _manager;
        private string _sectorId;
        private int _sectorIndex;
        private string _perkId;
        private PerkDescription _perkDescription;
        private ThreatDescription _threatDescription;
        private double _tooltipTime;
        private double _tooltipActivationDelayTime;
        private TooltipStateEnum _tooltipState;

        // PORTED_RVA: 0x4ff1e78
        public void Init(GameManager manager, string sectorId, int sectorIndex, string perkId, PerkDescription perkDescription, PerkStateEnum state, ThreatDescription threatDescription)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _sectorId = sectorId;
            _sectorIndex = sectorIndex;
            _perkId = perkId;
            _perkDescription = perkDescription;
            _threatDescription = threatDescription;
            UpdateView(perkDescription, state, threatDescription);
        }

        // PORTED_RVA: 0x4ff2090
        public void RunSelectionAnimation()
        {
            _selectionAnimation.Play(false);
        }

        // PORTED_RVA: 0x4ff1f3c
        private void UpdateView(PerkDescription perkDescription, PerkStateEnum state, ThreatDescription threatDescription)
        {
            string indexStr = (_sectorIndex + 1).ToString();
            _indexText.SetText(indexStr);
            _anotherIndexText.SetText(indexStr);
            if (perkDescription != null)
            {
                _perkIcon.sprite = _manager.LoadManager.GetSprite(perkDescription.Icon);
                _rarityState.State = perkDescription.Rarity;
            }

            if (threatDescription != null)
            {
                _threatIcon.sprite = _manager.LoadManager.GetSprite(threatDescription.Icon);
            }

            _perkIconStateGroup.State = (int)state;
            _threatIconState.State = state == PerkStateEnum.Filled ? 1 : 0;
        }

        // PORTED_RVA: 0x4ff20b4
        public void OnPointerDown(PointerEventData eventData)
        {
            _tooltipTime = 0d;
            _tooltipState = TooltipStateEnum.ActivationRequested;
        }

        // PORTED_RVA: 0x4ff20c4
        public void OnPointerUp(PointerEventData eventData)
        {
            _tooltipTime = 0d;
            _tooltipState = TooltipStateEnum.DeactivationRequested;
        }

        // PORTED_RVA: 0x4ff20d4
        private void ManageTooltipVisibility()
        {
            if (string.IsNullOrEmpty(_perkId))
            {
                return;
            }

            _tooltipTime += _manager.TsNow.Now;
            if (_tooltipState == TooltipStateEnum.DeactivationRequested)
            {
                _manager.ModelView.TooltipModelView.HideTooltip();
                _tooltipState = TooltipStateEnum.Empty;
            }
            else if (_tooltipState == TooltipStateEnum.ActivationRequested && _tooltipTime > _tooltipActivationDelayTime)
            {
                string description = LocalizationManager.GetTermTranslation(_perkDescription.Description);
                if (_perkDescription.DescriptionParameters.Length != 0)
                {
                    description = string.Format(description, _perkDescription.DescriptionParameters);
                }

                _manager.ModelView.TooltipModelView.ShowTranslatedTooltip(
                    LocalizationManager.GetTermTranslation(_perkDescription.Name),
                    description,
                    _tooltipPositionTransform.position,
                    Vector3.zero);
                _tooltipState = TooltipStateEnum.Shown;
            }
        }

        // PORTED_RVA: 0x4ff2378
        private void Update()
        {
            ManageTooltipVisibility();
        }

        // PORTED_RVA: 0x4ff237c
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            if (_tooltipState == TooltipStateEnum.Shown)
            {
                _manager.ModelView.TooltipModelView.HideTooltip();
                _tooltipState = TooltipStateEnum.Empty;
            }

            if (_selectionAnimation.IsPlaying)
            {
                _selectionAnimation.Stop();
            }
        }

        // PORTED_RVA: 0x4ff23ec
        public TerminalSectorPerkController()
        {
            _tooltipActivationDelayTime = 0.5d;
        }
    }
}
