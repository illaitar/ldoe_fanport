// PORTED_CLASS: Assets.Core.Game.Battle.Character.ObjectQualitySwitcher
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public class ObjectQualitySwitcher : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Character.ObjectStateContainer> GameObjects;
        private const string QualityPrefName = "quality";

        // PORTED_RVA: 0x4bc8398
        public void SetQualityUltraLow()
        {
            HandleQualityChange(0);
        }

        // PORTED_RVA: 0x4bc84dc
        public void SetQualityLow()
        {
            HandleQualityChange(1);
        }

        // PORTED_RVA: 0x4bc84e4
        public void SetQualityHigh()
        {
            HandleQualityChange(2);
        }

        // PORTED_RVA: 0x4bc84ec
        public void SetQualityUltra()
        {
            HandleQualityChange(3);
        }

        // PORTED_RVA: 0x4bc84f4
        public void ShowAll()
        {
            foreach (global::Assets.Core.Game.Battle.Character.ObjectStateContainer container in GameObjects)
            {
                container.Show();
            }
        }

        // PORTED_RVA: 0x4bc863c
        private void OnEnable()
        {
            global::Utils.LdoePlayerPrefs.ValueChanged += OnValueChanged;
        }

        // PORTED_RVA: 0x4bc86e0
        private void OnDisable()
        {
            global::Utils.LdoePlayerPrefs.ValueChanged -= OnValueChanged;
        }

        // PORTED_RVA: 0x4bc8784
        private void Start()
        {
            UpdateQuality();
        }

        // PORTED_RVA: 0x4bc87a0
        private void UpdateQuality()
        {
            HandleQualityChange(GetCurrentQuality());
        }

        // PORTED_RVA: 0x4bc87bc
        private int GetCurrentQuality()
        {
            return TranslateProjectQualityToSwitcherQuality(global::Utils.LdoePlayerPrefs.GetInt(QualityPrefName, 0));
        }

        // PORTED_RVA: 0x4bc8830
        private int TranslateProjectQualityToSwitcherQuality(int projectQualityLevel)
        {
            return projectQualityLevel + 1;
        }

        // PORTED_RVA: 0x4bc83a0
        private void HandleQualityChange(int qualityLevel)
        {
            foreach (global::Assets.Core.Game.Battle.Character.ObjectStateContainer container in GameObjects)
            {
                container.HandleVisibility(qualityLevel);
            }
        }

        // PORTED_RVA: 0x4bc88ec
        private void OnValueChanged(string key, object value)
        {
            if (key == QualityPrefName)
            {
                UpdateQuality();
            }
        }

        // PORTED_RVA: 0x4bc8968
        public ObjectQualitySwitcher()
        {
        }
    }
}
