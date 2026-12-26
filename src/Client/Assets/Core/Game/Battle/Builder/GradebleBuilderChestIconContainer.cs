// PORTED_CLASS: Assets.Core.Game.Battle.Builder.GradebleBuilderChestIconContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    [global::UnityEngine.CreateAssetMenuAttribute(fileName = "IconContainer", menuName = "ScriptableObjects/IconContainer", order = 1)]
    public class GradebleBuilderChestIconContainer : global::UnityEngine.ScriptableObject, global::UnityEngine.ISerializationCallbackReceiver
    {
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Builder.GradebleBuilderChestIcon> Icons;
        private global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Builder.GradebleBuilderChestIcon> _iconsDict;

        // PORTED_RVA: 0x4c388cc
        public global::Assets.Core.Game.Battle.Builder.GradebleBuilderChestIcon GetIcon(string iconName)
        {
            return _iconsDict[iconName];
        }

        // PORTED_RVA: 0x4c38984
        public void OnBeforeSerialize()
        {
        }

        // PORTED_RVA: 0x4c38988
        public void OnAfterDeserialize()
        {
            _iconsDict = new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Builder.GradebleBuilderChestIcon>();
            foreach (var icon in Icons)
            {
                icon.OnAfterDeserialize();
                _iconsDict[icon.IconName] = icon;
            }
        }

        // PORTED_RVA: 0x4c38cf0
        public GradebleBuilderChestIconContainer()
        {
        }
    }
}
