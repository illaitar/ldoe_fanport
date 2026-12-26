// PORTED_CLASS: Assets.Core.Game.Battle.Cats.CatGenerationContainerSO
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Diagnostics;
using Assets.Core.Game.Battle.Character;
using UnityEngine;

namespace Assets.Core.Game.Battle.Cats
{
    [CreateAssetMenu(fileName = "CatGeneratorContainer", menuName = "CatGeneratorContainer/Create New", order = 9999)]
    public class CatGenerationContainerSO : ScriptableObject
    {
        [Space]
        public List<CharacterGenerationBodypartsGroup> CatBodypartsGroups = new List<CharacterGenerationBodypartsGroup>();
        public List<CatMaterialProperties> CatsSkinMaterialProperties = new List<CatMaterialProperties>();

        [Space]
        public List<CharacterGenerationBodypartsGroup> KittenBodypartsGroups = new List<CharacterGenerationBodypartsGroup>();
        public List<CatMaterialProperties> KittensSkinMaterialProperties = new List<CatMaterialProperties>();
        public List<Color> CatGenderColors = new List<Color>();

        // PORTED_RVA: 0x4be5c60
        [Conditional("UNITY_EDITOR")]
        public void DebugAddressables()
        {
            foreach (CharacterGenerationBodypartsGroup group in CatBodypartsGroups)
            {
                group.DebugAddressables();
            }
            foreach (CatMaterialProperties properties in CatsSkinMaterialProperties)
            {
            }
            foreach (CharacterGenerationBodypartsGroup group in KittenBodypartsGroups)
            {
                group.DebugAddressables();
            }
            foreach (CatMaterialProperties properties in KittensSkinMaterialProperties)
            {
            }
        }

        // PORTED_RVA: 0x4be5f90
        public CatGenerationContainerSO()
        {
        }
    }
}
