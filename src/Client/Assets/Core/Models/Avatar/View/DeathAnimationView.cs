// PORTED_CLASS: Assets.Core.Models.Avatar.View.DeathAnimationView
using System.Collections.Generic;
using System.Linq;
using Extensions;
using UnityEngine;
using Utils;

namespace Assets.Core.Models.Avatar.View
{
    public class DeathAnimationView
    {
        private const string _ragdollSpineName = "spine";
        public static readonly List<bool> CutLimbsDisableBlood;
        public static readonly List<string> CutLimbsSoundDisableBlood;
        private readonly DeathForcesViews _forcesViews;
        private List<bool> _cutLimbs;
        private List<string> _cutLimbsSound;
        private bool _disableBlood;
        private bool _disableBloodChecked;

        // PORTED_RVA: 0x5f3ff3c
        public List<bool> CutLimbs
        {
            get
            {
                CheckDisableBlood();
                return _cutLimbs;
            }
        }

        // PORTED_RVA: 0x5f40024
        public List<string> CutLimbsSound
        {
            get
            {
                CheckDisableBlood();
                return _cutLimbsSound;
            }
        }

        // PORTED_RVA: 0x5f4003c
        public string DeathAnimationTrigger { get; set; }

        // PORTED_RVA: 0x5f4004c
        public float DeathAnimationDelay { get; set; }

        // PORTED_RVA: 0x5f40460
        static DeathAnimationView()
        {
            CutLimbsDisableBlood = new List<bool> { false, false, false, false, false };
            CutLimbsSoundDisableBlood = new List<string> { string.Empty, string.Empty, string.Empty, string.Empty, string.Empty };
        }

        // PORTED_RVA: 0x5f4005c
        public DeathAnimationView(string id, IDictionary<string, object> descrNode)
        {
            _forcesViews = new DeathForcesViews(descrNode.GetNode("forces"));
            _cutLimbs = descrNode.GetBoolList("cut_limbs");
            _cutLimbsSound = descrNode.GetStringList("cut_limbs_sound");
            DeathAnimationTrigger = descrNode.GetString("death_animation_trigger", string.Empty);
            DeathAnimationDelay = descrNode.GetFloat("death_animation_delay", 0f);
        }

        // PORTED_RVA: 0x5f401fc
        public Vector3 GetForceViewDirection(int index, Transform characterTransform, Vector3 playerPosition)
        {
            Vector3 force = _forcesViews.Values.ElementAt(index);
            CheckDisableBlood();
            if (!_disableBlood)
            {
                return characterTransform.TransformDirection(force);
            }
            if (_forcesViews.Keys.ElementAt(index) != _ragdollSpineName)
            {
                force = Vector3.zero;
            }
            Vector3 dir = (characterTransform.position - playerPosition).normalized;
            return new Vector3(dir.x, dir.y * force.y, dir.z * Mathf.Abs(force.z));
        }

        // PORTED_RVA: 0x5f3ff54
        private void CheckDisableBlood()
        {
            if (!_disableBloodChecked)
            {
                _disableBlood = Localization.DetectDeviceLanguage(false) == "Korean";
                _disableBloodChecked = true;
                if (_disableBlood)
                {
                    _cutLimbs = CutLimbsDisableBlood;
                    _cutLimbsSound = CutLimbsSoundDisableBlood;
                }
            }
        }
    }
}
