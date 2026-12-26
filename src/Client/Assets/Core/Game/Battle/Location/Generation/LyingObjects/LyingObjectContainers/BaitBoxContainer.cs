// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.BaitBoxContainer
using System.Linq;
using Assets.Core.Manager.Audio;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class BaitBoxContainer : LyingObjectContainer, ILyingObjectTriggerContainer, ILocationIntDataItemObjectContainer, ILocationSbyteDataItemObjectContainer
    {
        [Space]
        public MeshFilter MeshFilter;
        [Space]
        public Mesh[] MeshList;
        [Space]
        public GameObject Puddle;
        [Space]
        public ParticleSystem ParticleSystemHit;
        public ParticleSystem ParticleSystemDeath;
        [Space]
        public Transform SoundTransform;
        public string[] SoundList;
        protected ISoundUnit _sound;
        private int MaxHealh;

        // PORTED_RVA: 0x4aea240
        public void InitTrigger(bool state)
        {
            IsDestroyed(state);
        }

        // PORTED_RVA: 0x4aea2f4
        public void UpdateTrigger(bool state)
        {
            IsDestroyed(state);
        }

        // PORTED_RVA: 0x4aea2f8
        public void InitLocationIntDataItem(int value)
        {
            MaxHealh = value;
        }

        // PORTED_RVA: 0x4aea300
        public void UpdateLocationIntDataItem(int oldValue, int newValue, float delay)
        {
            BoxUpdateState(newValue);
            PlaySound(newValue);
        }

        // PORTED_RVA: 0x4aea8fc
        public void InitLocationSbyteDataItem(sbyte value)
        {
        }

        // PORTED_RVA: 0x4aea900
        public void UpdateLocationSbyteDataItem(sbyte oldValue, sbyte newValue)
        {
        }

        // PORTED_RVA: 0x4aea244
        private void IsDestroyed(bool state)
        {
            Puddle.SetActive(state);
            if (state)
            {
                ParticleSystemDeath.Play();
                MeshFilter.sharedMesh = MeshList.FirstOrDefault();
            }
            else
            {
                MeshFilter.sharedMesh = MeshList.LastOrDefault();
            }
        }

        // PORTED_RVA: 0x4aea32c
        private void BoxUpdateState(int health)
        {
            if (MeshList == null)
            {
                return;
            }

            if (health == 0)
            {
                IsDestroyed(true);
                return;
            }

            if (MaxHealh == health)
            {
                IsDestroyed(false);
                return;
            }

            ParticleSystemHit.Play();
            float ratio = (float)health / MaxHealh * MeshList.Length;
            float clamped = ratio >= 1f ? ratio : 1f;
            int index = float.IsInfinity(clamped) ? int.MinValue : (int)clamped;
            MeshFilter.sharedMesh = MeshList[index];
        }

        // PORTED_RVA: 0x4aea408
        protected void PlaySound(int health)
        {
            if (SoundList == null)
            {
                return;
            }

            string sound;
            if (health == 0)
            {
                sound = SoundList.LastOrDefault();
            }
            else
            {
                float ratio = (float)health / MaxHealh * SoundList.Length;
                float clamped = ratio >= 1f ? ratio : 1f;
                int index = float.IsInfinity(clamped) ? int.MinValue : (int)clamped;
                sound = SoundList[index];
            }

            _sound = SoundTransform == null ? ViewContext.SoundManager.PlaySound(sound) : ViewContext.SoundManager.PlaySound(sound, SoundTransform);
        }

        // PORTED_RVA: 0x4aea904
        public BaitBoxContainer()
        {
        }
    }
}
