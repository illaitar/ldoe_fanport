// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ProcessingDialog.ProcessingThreatInteractiveItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using I2.Loc;
using TMPro;
using UnityEngine;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ProcessingDialog
{
    public sealed class ProcessingThreatInteractiveItem : BaseInteractiveDialogItem
    {
        [SerializeField]
        private CustomText _descriptionLabel;
        [SerializeField]
        private StateGroup _complexityState;
        [SerializeField]
        private CustomText _lvlLabel;
        private RitualThreatDescription _description;

        // PORTED_RVA: 0x4f7f438
        // PORTED_RVA: 0x4f7f440
        public int ComplexityIndex { get; private set; } = -1;

        // PORTED_RVA: 0x4f7f448
        protected override void OnInit(params object[] args)
        {
            _description = args.GetValue<RitualThreatDescription>(0);
            ComplexityIndex = args.GetValue<int>(1);
            DrawItem(_manager);
        }

        // PORTED_RVA: 0x4f7f4e8
        private void DrawItem(GameManager manager)
        {
            _icon.sprite = manager.LoadManager.GetSprite(_description.IconId);
            _descriptionLabel.SetText(_description.GetThreatDescription(manager, true));
        }

        // PORTED_RVA: 0x4f7f56c
        protected override bool IsCallClicked()
        {
            return _isInited && _description.Requirement.Check(_manager.Player, _manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x4f7e664
        public void SetCurrentComplexity(int selectedComplexityIndex, ProcessingPanelDescription panelDescription)
        {
            _lvlLabel.gameObject.SetSafeActive(ComplexityIndex == selectedComplexityIndex);
            int state = selectedComplexityIndex >= ComplexityIndex ? selectedComplexityIndex + 2 : 1;
            _complexityState.State = _description.Requirement.Check(_manager.Player, _manager.EntityContext.Arguments) ? state : 0;
            _lvlLabel.SetText(LocalizationManager.GetTermTranslation(panelDescription.ThreatsComplexityTerm[ComplexityIndex], true, 0, true, false, null, null, true));
        }

        // PORTED_RVA: 0x4f7f66c
        protected override void OnItemSelected(bool isSelected)
        {
        }

        // PORTED_RVA: 0x4f7f670
        protected override void InnerOnPointerDown()
        {
        }

        // PORTED_RVA: 0x4f7f674
        protected override void InnerOnPointerUp()
        {
        }

        // PORTED_RVA: 0x4f7f678
        protected override void InnerOnPointerClick()
        {
        }

        // PORTED_RVA: 0x4f7f67c
        protected override void InnerDispose()
        {
            ComplexityIndex = -1;
        }

        // PORTED_RVA: 0x4f7f688
        public ProcessingThreatInteractiveItem()
        {
        }
    }
}
