// PORTED_CLASS: I2.Loc.LanguageSourceAsset
using UnityEngine;

namespace I2.Loc
{
    [CreateAssetMenu(fileName = "I2Languages", menuName = "I2 Localization/LanguageSource", order = 1)]
    public class LanguageSourceAsset : ScriptableObject, ILanguageSource
    {
        public LanguageSourceData mSource = new LanguageSourceData();

        // PORTED_RVA: 0x8c7a4f4
        // PORTED_RVA: 0x8c7a4fc
        public LanguageSourceData SourceData
        {
            get => mSource;
            set => mSource = value;
        }

        // PORTED_RVA: 0x8c7a504
        public LanguageSourceAsset()
        {
        }
    }
}
