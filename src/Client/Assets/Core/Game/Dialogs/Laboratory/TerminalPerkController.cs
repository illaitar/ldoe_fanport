// PORTED_CLASS: Assets.Core.Game.Dialogs.Laboratory.TerminalPerkController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using I2.Loc;
using LdoeClient.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Laboratory
{
    public class TerminalPerkController : ControllerBase
    {
        [SerializeField]
        private CustomText _text;
        [SerializeField]
        private Image _icon;
        [SerializeField]
        private Button _button;
        [SerializeField]
        private Animator _animator;
        [SerializeField]
        private StateGroup _selectionStateGroup;
        [SerializeField]
        private StateGroup _rarityStateGroup;
        [SerializeField]
        private CustomText _rarityText;
        private GameManager _manager;
        private string _perkId;
        private Selection<string> _selection;
        private bool _isSelectable;
        private PerkDescription _perkDescription;
        private LaboratoryTerminalPerksDescription _laboratoryTerminalPerksDescription;
        private bool _isClickable;

        // PORTED_RVA: 0x4fd2648
        public void Init(GameManager manager, string perkId, Selection<string> selection, bool isSelectable, PerkDescription perkDescription, LaboratoryTerminalPerksDescription laboratoryTerminalPerksDescription)
        {
            _manager = manager;
            _perkId = perkId;
            _selection = selection;
            _isSelectable = isSelectable;
            _perkDescription = perkDescription;
            _laboratoryTerminalPerksDescription = laboratoryTerminalPerksDescription;
            _selectionStateGroup.State = 0;
            _rarityStateGroup.State = perkDescription.Rarity;
            _isClickable = true;
            if (!string.IsNullOrEmpty(_perkId))
            {
                _icon.sprite = _manager.LoadManager.GetSprite(_perkDescription.Icon);
                _text.SetText(LocalizationManager.GetTermTranslation(_perkDescription.Name));
                string rarityTerm;
                if (perkDescription.Rarity == 2)
                {
                    rarityTerm = _laboratoryTerminalPerksDescription.Rarity2Term;
                }
                else if (perkDescription.Rarity == 1)
                {
                    rarityTerm = _laboratoryTerminalPerksDescription.Rarity1Term;
                }
                else
                {
                    rarityTerm = _laboratoryTerminalPerksDescription.Rarity0Term;
                }
                _rarityText.text = LocalizationManager.GetTermTranslation(rarityTerm);
            }
            else
            {
                _text.SetText(string.Empty);
            }

            Attach();
        }

        // PORTED_RVA: 0x4fd5770
        public void RunHideAnimation()
        {
            _animator.SetTrigger("ToHidden");
        }

        // PORTED_RVA: 0x4fd57c4
        public void RunShowAnimation()
        {
            _animator.SetTrigger("ToVisible");
        }

        // PORTED_RVA: 0x4fd5970
        public void TriggerClickability(bool isClickable)
        {
            _isClickable = isClickable;
        }

        // PORTED_RVA: 0x4fd5868
        private void Attach()
        {
            _button.onClick.AddListener(OnClick);
            _selection.Selected += OnSelect;
        }

        // PORTED_RVA: 0x4fd5978
        private void Detach()
        {
            _button.onClick.RemoveListener(OnClick);
            if (_selection != null)
            {
                _selection.Selected -= OnSelect;
            }
        }

        // PORTED_RVA: 0x4fd5a90
        private void OnClick()
        {
            if (_isClickable && _isSelectable)
            {
                _selection.Item = _perkId;
                _selectionStateGroup.State = 1;
            }
        }

        // PORTED_RVA: 0x4fd5b18
        private void OnSelect(Selection<string> self, string prevPerkId, string currentPerkId)
        {
            if (!_isSelectable)
            {
                return;
            }

            bool isSelected = !string.IsNullOrEmpty(_perkId) && _perkId == currentPerkId;
            _selectionStateGroup.State = isSelected ? 1 : 0;
        }

        // PORTED_RVA: 0x4fd5b88
        public override void Dispose()
        {
            Detach();
        }

        // PORTED_RVA: 0x4fd5b8c
        public TerminalPerkController()
        {
        }
    }
}
