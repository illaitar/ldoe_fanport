// PORTED_CLASS: UnityEngine.UI.Extensions.DropDownListItem
using System;

namespace UnityEngine.UI.Extensions
{
    [Serializable]
    public class DropDownListItem
    {
        [SerializeField]
        private string _caption;

        [SerializeField]
        private Sprite _image;

        [SerializeField]
        private bool _isDisabled;

        [SerializeField]
        private string _id;

        public Action OnSelect;

        internal Action OnUpdate;

        public string Caption
        {
            // PORTED_RVA: 0x9556ab8
            get => _caption;
            // PORTED_RVA: 0x9556ac0
            set
            {
                _caption = value;
                if (OnUpdate != null)
                {
                    OnUpdate();
                }
            }
        }

        public Sprite Image
        {
            // PORTED_RVA: 0x9556af8
            get => _image;
            // PORTED_RVA: 0x9556b00
            set
            {
                _image = value;
                if (OnUpdate != null)
                {
                    OnUpdate();
                }
            }
        }

        public bool IsDisabled
        {
            // PORTED_RVA: 0x9556b38
            get => _isDisabled;
            // PORTED_RVA: 0x9556b40
            set
            {
                _isDisabled = value;
                if (OnUpdate != null)
                {
                    OnUpdate();
                }
            }
        }

        public string ID
        {
            // PORTED_RVA: 0x9556b60
            get => _id;
            // PORTED_RVA: 0x9556b68
            set => _id = value;
        }

        // PORTED_RVA: 0x9556b70
        public DropDownListItem(string caption = "", string inId = "", Sprite image = null, bool disabled = false, Action onSelect = null)
        {
            _caption = caption;
            _image = image;
            _id = inId;
            _isDisabled = disabled;
            OnSelect = onSelect;
        }
    }
}
