// PORTED_CLASS: Client.Game.Battle.Location.SunLight.SunLightSystemDayTimeData
using System;
using UnityEngine;

namespace Client.Game.Battle.Location.SunLight
{
    [CreateAssetMenu(fileName = "SunLightSystemDayTimeData.asset", menuName = "SunLightSystemDayTimeData", order = 99)]
    public class SunLightSystemDayTimeData : ScriptableObject
    {
        [Header("Main")]
        [SerializeField]
        private SunLightSystemDayTime dayTime;

        [SerializeField]
        private Color sunColor = Color.white;

        [Header("Environment")]
        [SerializeField]
        private Color skyColor = Color.white;

        [SerializeField]
        private Color equatorColor = Color.white;

        [SerializeField]
        private Color groundColor = Color.white;

        [Header("Shadows")]
        [SerializeField]
        private Color shadowsColor = Color.black;

        [Header("Fog")]
        [SerializeField]
        private Vector2 fogDistance = new Vector2(25f, 35f);

        [SerializeField]
        private Color fogColor = new Color(0.46f, 0.56f, 1f, 1f);

        // PORTED_RVA: 0x5252520
        public SunLightSystemDayTime DayTime => dayTime;

        // PORTED_RVA: 0x5252528
        public Vector2 FogDistance => fogDistance;

        // PORTED_RVA: 0x5252530
        public Color FogColor => fogColor;

        // PORTED_RVA: 0x525253c
        public Color GetColor(SunLightSystemColorType colorType)
        {
            switch (colorType)
            {
                case SunLightSystemColorType.SunColor:
                    return sunColor;
                case SunLightSystemColorType.SkyColor:
                    return skyColor;
                case SunLightSystemColorType.EquatorColor:
                    return equatorColor;
                case SunLightSystemColorType.GroundColor:
                    return groundColor;
                case SunLightSystemColorType.ShadowsColor:
                    return shadowsColor;
                default:
                    throw new ArgumentOutOfRangeException("colorType", colorType, null);
            }
        }

        // PORTED_RVA: 0x5252650
        public SunLightSystemDayTimeData()
        {
        }
    }
}
