// PORTED_CLASS: Assets.Core.Models.Audio.AudioView
using System.Collections.Generic;
using Assets.Core.Manager;
using Extensions;

namespace Assets.Core.Models.Audio
{
    public class AudioView
    {
        public bool IsLoud;
        public bool Loop;
        private double _lastPlay;

        // PORTED_RVA: 0x5f42468
        public string Id { get; }

        // PORTED_RVA: 0x5f42470
        public double Delay { get; }

        // PORTED_RVA: 0x5f42478
        public double Length { get; }

        // PORTED_RVA: 0x5f42480
        public string VolumeCurve { get; }

        // PORTED_RVA: 0x5f42488
        public float SpacialBlend { get; }

        // PORTED_RVA: 0x5f42490
        public int FrameLimit { get; }

        // PORTED_RVA: 0x5f42498
        public int CustomMaxDistance { get; }

        // PORTED_RVA: 0x5f424a0
        public string PathAddressables { get; }

        // PORTED_RVA: 0x5f424a8
        public bool DynamicReleaseAsset { get; }

        // PORTED_RVA: 0x5f424b0
        public float FadeOut { get; }

        // PORTED_RVA: 0x5f424b8
        public float FadeIn { get; }

        // PORTED_RVA: 0x5f424c0
        public AudioView(string id, IDictionary<string, object> descrNode)
        {
            Id = id;
            Delay = descrNode.GetDouble("delay");
            FadeIn = descrNode.GetFloat("fade_in");
            FadeOut = descrNode.GetFloat("fade_out");
            Length = descrNode.GetDouble("length");
            IsLoud = descrNode.GetBool("is_loud");
            Loop = descrNode.GetBool("loop");
            VolumeCurve = descrNode.GetString("volume_curve", "");
            SpacialBlend = descrNode.GetFloat("spacial_blend", -1f);
            FrameLimit = descrNode.GetInt("frameLimit", 3);
            CustomMaxDistance = descrNode.GetInt("max_distance", -1);
            PathAddressables = descrNode.GetString("path_addressables", "");
            DynamicReleaseAsset = descrNode.GetBool("dynamic_release_asset");
        }

        // PORTED_RVA: 0x5f42778
        private void DebugAddressables()
        {
        }

        // PORTED_RVA: 0x5f4277c
        public bool CheckPlay()
        {
            return GameManager.Instance.TsNow.Now - _lastPlay >= Delay;
        }

        // PORTED_RVA: 0x5f42870
        public void Play()
        {
            _lastPlay = GameManager.Instance.TsNow.Now;
        }
    }
}
