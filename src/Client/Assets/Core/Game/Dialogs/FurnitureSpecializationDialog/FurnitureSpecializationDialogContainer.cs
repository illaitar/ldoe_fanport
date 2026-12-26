// PORTED_CLASS: Assets.Core.Game.Dialogs.FurnitureSpecializationDialog.FurnitureSpecializationDialogContainer
using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.FurnitureSpecializationDialog
{
    public class FurnitureSpecializationDialogContainer : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private Button _closeButton;
        [Space]
        [SerializeField]
        private CustomText _nameText;
        [SerializeField]
        private CustomText _levelText;
        [SerializeField]
        private Localize _description;
        [SerializeField]
        private List<Image> _mercenaryIcons;
        [Space]
        [SerializeField]
        private StateGroup _panelsState;
        [SerializeField]
        private Button _progressButton;
        [SerializeField]
        private Button mercenariesButton;
        [SerializeField]
        private ProgressPanel _progressPanel;

        // PORTED_RVA: 0x517ab44
        public GameObject Root => _root;

        // PORTED_RVA: 0x517ab4c
        public Button CloseButton => _closeButton;

        // PORTED_RVA: 0x517ab54
        public List<Image> MercenaryIcons => _mercenaryIcons;

        // PORTED_RVA: 0x517ab5c
        public Button ProgressButton => _progressButton;

        // PORTED_RVA: 0x517ab64
        public Button MercenariesButton => mercenariesButton;

        // PORTED_RVA: 0x517ab6c
        public ProgressPanel ProgressPanel => _progressPanel;

        // PORTED_RVA: 0x517a4e8
        public void SetNameText(string labelText)
        {
            _nameText.text = labelText;
        }

        // PORTED_RVA: 0x517a500
        public void SetLvlText(string levelText)
        {
            _levelText.text = levelText;
        }

        // PORTED_RVA: 0x517a518
        public void SetDescription(string description)
        {
            _description.Term = description;
        }

        // PORTED_RVA: 0x517aa78
        public void SetPanelsState(int state)
        {
            _panelsState.State = state;
        }

        // PORTED_RVA: 0x517ab74
        public FurnitureSpecializationDialogContainer()
        {
        }
    }
}
