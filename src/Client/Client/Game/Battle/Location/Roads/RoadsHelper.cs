// PORTED_CLASS: Client.Game.Battle.Location.Roads.RoadsHelper
using System;
using Assets.Core.Game.Battle.Location.SunLight;
using Assets.Core.Manager;
using Assets.Core.Models.Location;
using Client.Game.Battle.Location.Roads.TracesDrawer;
using UnityEngine;

namespace Client.Game.Battle.Location.Roads
{
    public static class RoadsHelper
    {
        private const float SnowUltraTexelDensity = 17.07f;
        private const float SnowHighTexelDensity = 12.6f;
        private const float SnowLowTexelDensity = 8.86f;
        private const float SnowUltraLowTexelDensity = 5.12f;
        private const float MiasmUltraTexelDensity = 25.93f;
        private const float MiasmHighTexelDensity = 17.07f;
        private const float MiasmLowTexelDensity = 10.24f;
        private const float MiasmUltraLowTexelDensity = 5.12f;
        private const float MinTextureSize = 256f;
        private const float MaxTextureSize = 1024f;
        private const float BrushPowerBasicMultiplier = 2f;
        private const float BrushScaleBasicMultiplier = 2.25f;

        // PORTED_RVA: 0x52556dc
        public static byte ConvertStringToByteMask(string channelMask)
        {
            return (byte)ConvertStringToChannelMask(channelMask);
        }

        // PORTED_RVA: 0x5255a98
        public static ChannelMask ConvertStringToChannelMask(string channelMask)
        {
            switch (channelMask)
            {
                case "none":
                    return ChannelMask.None;
                case "red":
                    return ChannelMask.Red;
                case "green":
                    return ChannelMask.Green;
                case "blue":
                    return ChannelMask.Blue;
                case "alpha":
                    return ChannelMask.Alpha;
                case "red_and_green":
                    return ChannelMask.RedAndGreen;
                case "red_and_blue":
                    return ChannelMask.RedAndBlue;
                case "red_and_alpha":
                    return ChannelMask.RedAndAlpha;
                case "green_and_blue":
                    return ChannelMask.GreenAndBlue;
                case "green_and_alpha":
                    return ChannelMask.GreenAndAlpha;
                case "blue_and_alpha":
                    return ChannelMask.BlueAndAlpha;
                case "red_and_green_and_blue":
                    return ChannelMask.RedAndGreenAndBlue;
                case "red_and_green_and_alpha":
                    return ChannelMask.RedAndGreenAndAlpha;
                case "red_and_blue_and_alpha":
                    return ChannelMask.RedAndBlueAndAlpha;
                case "green_and_blue_and_alpha":
                    return ChannelMask.GreenAndBlueAndAlpha;
                case "red_and_green_and_blue_and_alpha":
                    return ChannelMask.RedAndGreenAndBlueAndAlpha;
                default:
                    return GetDefaultChannelMask(channelMask);
            }
        }

        // PORTED_RVA: 0x5255f60
        public static CoverageDensityMode ConvertStringToCoverageDensityMode(string mode)
        {
            if (mode == "snow")
            {
                return CoverageDensityMode.Snow;
            }
            if (mode == "miasm")
            {
                return CoverageDensityMode.Miasm;
            }
            return CoverageDensityMode.Snow;
        }

        // PORTED_RVA: 0x5255fe4
        public static int CalcTextureSize(GameManager manager, Vector2Int worldSize, CoverageDensityMode coverageDencityMode)
        {
            float texelDensity = GetTexelDensity(manager, coverageDencityMode);
            int maxDimension = Math.Max(worldSize.x, worldSize.y);
            return (int)Mathf.Clamp(texelDensity * maxDimension, MinTextureSize, MaxTextureSize);
        }

        // PORTED_RVA: 0x525626c
        public static float CalcBrushScale(int textureSize)
        {
            return Mathf.Clamp01(textureSize / MaxTextureSize * BrushScaleBasicMultiplier);
        }

        // PORTED_RVA: 0x5256294
        public static float CalcBrushPower(int textureSize)
        {
            return MaxTextureSize / textureSize * BrushPowerBasicMultiplier;
        }

        // PORTED_RVA: 0x52562ac
        public static Texture2D CreateEmptyTexture(TextureFormat textureFormat)
        {
            Texture2D texture = new Texture2D(1, 1, textureFormat, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.SetPixel(0, 0, Color.clear);
            texture.Apply();
            return texture;
        }

        // PORTED_RVA: 0x5255f58
        private static ChannelMask GetDefaultChannelMask(string wrongMask)
        {
            return ChannelMask.Red;
        }

        // PORTED_RVA: 0x5256050
        public static float GetTexelDensity(GameManager gameManager, CoverageDensityMode coverageDencityMode)
        {
            if (coverageDencityMode == CoverageDensityMode.Miasm)
            {
                if (gameManager.QualityChanged.Item == GraphicsQuality.Ultra)
                {
                    return MiasmUltraTexelDensity;
                }
                if (gameManager.QualityChanged.Item == GraphicsQuality.High)
                {
                    return MiasmHighTexelDensity;
                }
                if (gameManager.QualityChanged.Item == GraphicsQuality.Low)
                {
                    return MiasmLowTexelDensity;
                }
                return MiasmUltraLowTexelDensity;
            }
            if (coverageDencityMode == CoverageDensityMode.Snow)
            {
                if (gameManager.QualityChanged.Item == GraphicsQuality.Ultra)
                {
                    return SnowUltraTexelDensity;
                }
                if (gameManager.QualityChanged.Item == GraphicsQuality.High)
                {
                    return SnowHighTexelDensity;
                }
                if (gameManager.QualityChanged.Item == GraphicsQuality.Low)
                {
                    return SnowLowTexelDensity;
                }
                return SnowUltraLowTexelDensity;
            }
            return SnowUltraLowTexelDensity;
        }

        // PORTED_RVA: 0x52535e8
        public static float GetWorldSizeToLocationSizeRatio(TracesDrawerDescription decription, LocationDescription locationDescription)
        {
            if (!decription.NeedDecrease)
            {
                return 1f;
            }
            int locationMax = Math.Max(locationDescription.ChunksCountX, locationDescription.ChunksCountZ);
            int decreasedMax = Math.Max(decription.DecreasedSize.x, decription.DecreasedSize.y);
            return (float)locationMax / decreasedMax;
        }

        // PORTED_RVA: 0x525359c
        public static Vector2Int GetWorldSize(TracesDrawerDescription decription, LocationDescription locationDescription)
        {
            if (decription.NeedDecrease &&
                decription.DecreasedSize.x < locationDescription.ChunksCountX &&
                decription.DecreasedSize.y < locationDescription.ChunksCountZ)
            {
                return CalculateEffectiveLocationSize(decription, locationDescription);
            }
            return CalculateWorldSize(locationDescription);
        }

        // PORTED_RVA: 0x52527d0
        public static Vector4 GetVectorChannelMask(byte channelMask)
        {
            return new Vector4(
                (channelMask & 1) != 0 ? 1f : 0f,
                (channelMask & 2) != 0 ? 1f : 0f,
                (channelMask & 4) != 0 ? 1f : 0f,
                (channelMask & 8) != 0 ? 1f : 0f);
        }

        // PORTED_RVA: 0x52563a0
        private static Vector2Int CalculateEffectiveLocationSize(TracesDrawerDescription decription, LocationDescription locationDescription)
        {
            return CalculateSize(decription.DecreasedSize.x, decription.DecreasedSize.y, locationDescription.ChunkScale);
        }

        // PORTED_RVA: 0x525635c
        public static Vector2Int CalculateWorldSize(LocationDescription locationDescription)
        {
            return CalculateSize(locationDescription.ChunksCountX, locationDescription.ChunksCountZ, locationDescription.ChunkScale);
        }

        // PORTED_RVA: 0x52563ec
        private static Vector2Int CalculateSize(int sizeX, int sizeY, float chunkScale)
        {
            int size = (int)(Math.Max(sizeX, sizeY) * chunkScale);
            return new Vector2Int(size, size);
        }
    }
}
