// PORTED_CLASS: Assets.Core.Game.UI.ButtonSound
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.UI
{
    [RequireComponent(typeof(Button))]
    public class ButtonSound : MonoBehaviour
    {
        [SerializeField]
        private string _soundName;
        private Button _button;

        // PORTED_RVA: 0x47fbd98
        public string SoundName => _soundName;

        // PORTED_RVA: 0x47fbda0
        private void Awake()
        {
            _button = GetComponent<Button>();
            _button.onClick.AddListener(OnClick);
        }

        // PORTED_RVA: 0x47fbe64
        private void OnDestroy()
        {
            _button.onClick.RemoveListener(OnClick);
        }

        // PORTED_RVA: 0x47fbef4
        private void OnClick()
        {
            GameManager.Instance.SoundManager.PlaySound(_soundName);
        }

        // PORTED_RVA: 0x47fbf68
        public ButtonSound()
        {
        }
    }
}
