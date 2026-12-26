// PORTED_CLASS: Assets.Core.Game.Battle.Location.Decoration.DecorDestruction
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Decoration
{
    public class DecorDestruction : MonoBehaviour
    {
        public Collider TriggerCollider;
        [Space]
        public List<MeshRenderer> Renderers = new List<MeshRenderer>();
        public List<MeshRenderer> RenderersBroken = new List<MeshRenderer>();
        public SfxInstanceController BreakSfx;
        [Space]
        [SerializeField]
        private string _breakSound;
        private bool _broken;
        private SoundManager _soundManager;

        // PORTED_RVA: 0x4b758c8
        public void Awake()
        {
            foreach (MeshRenderer renderer in RenderersBroken)
            {
                renderer.enabled = false;
            }
        }

        // PORTED_RVA: 0x4b759fc
        public void Init(SoundManager soundManager)
        {
            _soundManager = soundManager;
        }

        // PORTED_RVA: 0x4b75a04
        public void OnTriggerEnter(Collider other)
        {
            Break();
        }

        // PORTED_RVA: 0x4b75a08
        private void Break()
        {
            if (_broken)
            {
                return;
            }

            foreach (MeshRenderer renderer in Renderers)
            {
                renderer.enabled = false;
            }

            foreach (MeshRenderer renderer in RenderersBroken)
            {
                renderer.enabled = true;
            }

            if (BreakSfx != null)
            {
                BreakSfx.Play();
            }

            TriggerCollider.enabled = false;
            _broken = true;
            PlayBreakSound();
        }

        // PORTED_RVA: 0x4b75c9c
        private void PlayBreakSound()
        {
            if (_soundManager != null && !string.IsNullOrEmpty(_breakSound))
            {
                _soundManager.PlaySound(_breakSound, transform);
            }
        }

        // PORTED_RVA: 0x4b75d58
        public DecorDestruction()
        {
        }
    }
}
