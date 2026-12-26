// PORTED_CLASS: Assets.Core.Game.Dialogs.LocalizedTextBinding
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using I2.Loc;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    public sealed class LocalizedTextBinding
    {
        private readonly TextElement _element;
        private string _term;

        // PORTED_RVA: 0x4d44ff8
        // PORTED_RVA: 0x4d44160
        public string Term
        {
            get => _term;
            set
            {
                _term = value;
                Localize();
            }
        }

        // PORTED_RVA: 0x4d43fd0
        public LocalizedTextBinding(TextElement element)
        {
            _element = element;
            _element.RegisterCallback<AttachToPanelEvent>(OnAttachToPanel);
            _element.RegisterCallback<DetachFromPanelEvent>(OnDetachFromPanel);
        }

        // PORTED_RVA: 0x4d4516c
        private void OnAttachToPanel(AttachToPanelEvent attachEvent)
        {
            LocalizationManager.OnLocalizeEvent += Localize;
            Localize();
        }

        // PORTED_RVA: 0x4d45218
        private void OnDetachFromPanel(DetachFromPanelEvent detachEvent)
        {
            LocalizationManager.OnLocalizeEvent -= Localize;
        }

        // PORTED_RVA: 0x4d45000
        private void Localize()
        {
            if (string.IsNullOrEmpty(_term))
            {
                return;
            }

            string text = LocalizationManager.GetTermTranslation(_term, true, 0, true, false, null, null, true);
            if (_element is ILocalizedElement localizedElement && localizedElement.IsUppercase)
            {
                text = text.ToUpperInvariant();
            }

            _element.text = text;
        }
    }
}
