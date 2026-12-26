// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterGenerationData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Customization;
using Assets.Core.Manager;
using Assets.Core.Models.Characters.Skins;
using Assets.Core.Models.Characters.Views;
using Assets.Core.Models.Resources;

namespace Assets.Core.Game.Battle.Character
{
    public struct CharacterGenerationData : IEquatable<CharacterGenerationData>
    {
        public readonly int Gender;
        public readonly int SkinColor;
        public readonly int HaircutColor;
        public readonly int Haircut;
        public readonly int Beard;
        public readonly List<BodyPartMeshModifyData> MashesModificationsData;
        public List<int> Clothes;
        public bool Undressed;
        public bool NeedToGenerateTexture;

        // PORTED_RVA: 0x4bba408
        // PORTED_RVA: 0x4bba410
        public int RenderTextureSize { get; private set; }

        // PORTED_RVA: 0x4bba418
        // PORTED_RVA: 0x4bba420
        public int CacheVariant { get; private set; }

        // PORTED_RVA: 0x4bba428
        public CharacterGenerationData(int gender, int skinColor, int haircutColor, int haircut, int beard, int head, int mask, int torso, int legs, int feet, int backpack, bool needToGenerateTexture = true)
        {
            Gender = gender;
            SkinColor = skinColor;
            NeedToGenerateTexture = needToGenerateTexture;
            HaircutColor = haircutColor;
            Haircut = haircut;
            Beard = beard;
            Undressed = false;
            Clothes = new List<int>
            {
                head,
                mask,
                torso,
                legs,
                feet,
                backpack
            };
            MashesModificationsData = new List<BodyPartMeshModifyData>
            {
                BodyPartMeshModifyData.StandardMeshData,
                BodyPartMeshModifyData.StandardMeshData,
                BodyPartMeshModifyData.StandardMeshData,
                BodyPartMeshModifyData.StandardMeshData,
                BodyPartMeshModifyData.StandardMeshData,
                BodyPartMeshModifyData.StandardMeshData
            };
            RenderTextureSize = 2048;
            CacheVariant = 0;
        }

        // PORTED_RVA: 0x4bbaa40
        public CharacterGenerationData(CustomizationViewDescription viewDescription, int gender, int skinColor, int haircutColor, int haircut, int beard, int head, int mask, int torso, int legs, int feet, int backpack, bool needToGenerateTexture = true)
        {
            NeedToGenerateTexture = needToGenerateTexture;
            Gender = gender == 1 ? 1 : 0;
            SkinColor = viewDescription.Stats["skin_color"].Keys.Contains(skinColor) ? skinColor : 0;
            HaircutColor = viewDescription.Stats["hair_color"].Keys.Contains(haircutColor) ? haircutColor : 0;
            Haircut = viewDescription.Stats[gender == 0 ? "hair_man" : "hair_woman"].Keys.Contains(haircut) ? haircut : -1;
            if (gender == 0)
            {
                Beard = viewDescription.Stats["beard"].Keys.Contains(beard) ? beard : -1;
            }
            else
            {
                Beard = -1;
            }

            Undressed = false;
            Clothes = new List<int>
            {
                head,
                mask,
                torso,
                legs,
                feet,
                backpack
            };
            MashesModificationsData = new List<BodyPartMeshModifyData>
            {
                BodyPartMeshModifyData.StandardMeshData,
                BodyPartMeshModifyData.StandardMeshData,
                BodyPartMeshModifyData.StandardMeshData,
                BodyPartMeshModifyData.StandardMeshData,
                BodyPartMeshModifyData.StandardMeshData,
                BodyPartMeshModifyData.StandardMeshData
            };
            RenderTextureSize = 2048;
            CacheVariant = 0;
        }

        // PORTED_RVA: 0x4bbb1d8
        public CharacterGenerationData(GameManager manager, CharacterModelView characterModelView, bool hideBackpack = false, bool useCustomPreview = true, bool needToGenerateTexture = true)
        {
            NeedToGenerateTexture = needToGenerateTexture;
            IDictionary<string, IResource> stats = characterModelView.Model.Stats;
            Gender = stats.ContainsKey("gender") ? (int)stats["gender"].GetAmount() : 0;
            SkinColor = stats.ContainsKey("skin_color") ? (int)stats["skin_color"].GetAmount() : -1;
            HaircutColor = stats.ContainsKey("hair_color") ? (int)stats["hair_color"].GetAmount() : -1;
            Haircut = stats.ContainsKey("hair") ? (int)stats["hair"].GetAmount() : -1;
            Beard = stats.ContainsKey("beard") ? (int)stats["beard"].GetAmount() : -1;
            Undressed = false;
            Clothes = new List<int>
            {
                characterModelView.SkinsView.GetBodyPartId(BodyPartTypes.HEAD, true),
                characterModelView.SkinsView.GetBodyPartId(BodyPartTypes.MASK, true),
                characterModelView.SkinsView.GetBodyPartId(BodyPartTypes.CHEST, true),
                characterModelView.SkinsView.GetBodyPartId(BodyPartTypes.LEGS, true),
                characterModelView.SkinsView.GetBodyPartId(BodyPartTypes.BOOTS, true),
                hideBackpack ? -1 : characterModelView.SkinsView.GetBodyPartId(BodyPartTypes.BACKPACK, useCustomPreview)
            };
            MashesModificationsData = new List<BodyPartMeshModifyData>
            {
                characterModelView.SkinsView.GetBodypartMeshData(BodyPartTypes.HEAD),
                BodyPartMeshModifyData.StandardMeshData,
                characterModelView.SkinsView.GetBodypartMeshData(BodyPartTypes.CHEST),
                characterModelView.SkinsView.GetBodypartMeshData(BodyPartTypes.LEGS),
                characterModelView.SkinsView.GetBodypartMeshData(BodyPartTypes.BOOTS),
                characterModelView.SkinsView.GetBodypartMeshData(BodyPartTypes.BACKPACK)
            };
            RenderTextureSize = 2048;
            CacheVariant = 0;
        }

        // PORTED_RVA: 0x4bbc0b4
        public CharacterGenerationData(int gender, int skinColor, int haircutColor, int haircut, int beard, IEnumerable<CharacterGenerationMeshData> meshesData, bool needToGenerateTexture = true)
        {
            NeedToGenerateTexture = needToGenerateTexture;
            Gender = gender;
            SkinColor = skinColor;
            HaircutColor = haircutColor;
            Haircut = haircut;
            Beard = beard;
            Undressed = false;
            Clothes = new List<int>();
            MashesModificationsData = new List<BodyPartMeshModifyData>();
            foreach (CharacterGenerationMeshData meshData in meshesData)
            {
                Clothes.Add(meshData.PartIndex);
                MashesModificationsData.Add(new BodyPartMeshModifyData
                {
                    Scale = meshData.Scale,
                    Pivot = meshData.Pivot
                });
            }

            RenderTextureSize = 2048;
            CacheVariant = 0;
        }

        // PORTED_RVA: 0x4bbc540
        public void SetRenderTextureSize(int renderTextureSize)
        {
            RenderTextureSize = renderTextureSize;
        }

        // PORTED_RVA: 0x4bbc548
        public void SetCacheVariant(int cacheVariant)
        {
            CacheVariant = cacheVariant;
        }

        // PORTED_RVA: 0x4bbc550
        public void RemoveClothes(CharacterSkins skins, int gender)
        {
            Undressed = true;
            Clothes = new List<int>
            {
                -1,
                -1,
                0,
                0,
                0,
                -1
            };
            Clothes[3] = skins.GetCurrentSkinByCategory(BodyPartTypes.LEGS, SkinCategories.PANTS).ViewDescription.GetBodyPartPreview(gender, BodyPartTypes.LEGS, 0, true);
        }

        // PORTED_RVA: 0x4bbca4c
        public override int GetHashCode()
        {
            return HashCode.Combine(Gender, SkinColor, HaircutColor, Haircut, Beard, CacheVariant, Combine(MashesModificationsData), Combine(Clothes));
        }

        // PORTED_RVA: 0x4bb5070
        public bool Equals(CharacterGenerationData other)
        {
            if (Clothes == null || MashesModificationsData == null)
            {
                return false;
            }

            if (Clothes.Count != other.Clothes.Count || MashesModificationsData.Count != other.MashesModificationsData.Count)
            {
                return false;
            }

            for (int i = 0; i < Clothes.Count; i++)
            {
                if (Clothes[i] != other.Clothes[i])
                {
                    return false;
                }
            }

            for (int i = 0; i < MashesModificationsData.Count; i++)
            {
                if (!other.MashesModificationsData[i].IsTheSame(MashesModificationsData[i]))
                {
                    return false;
                }
            }

            return NeedToGenerateTexture == other.NeedToGenerateTexture
                && Gender == other.Gender
                && SkinColor == other.SkinColor
                && HaircutColor == other.HaircutColor
                && Haircut == other.Haircut
                && Beard == other.Beard
                && CacheVariant == other.CacheVariant
                && Undressed == other.Undressed
                && RenderTextureSize == other.RenderTextureSize;
        }

        // PORTED_RVA: 0x4bbcb64
        public override bool Equals(object obj)
        {
            return obj is CharacterGenerationData other && Equals(other);
        }

        // PORTED_RVA: 0x65cc2fc
        private int Combine<T>(IEnumerable<T> items)
        {
            HashCode hashCode = default;
            if (items != null)
            {
                foreach (T item in items)
                {
                    hashCode.Add(item);
                }
            }

            return hashCode.ToHashCode();
        }
    }
}
