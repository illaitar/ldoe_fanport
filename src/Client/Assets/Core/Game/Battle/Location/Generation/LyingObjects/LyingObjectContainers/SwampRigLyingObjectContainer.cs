// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SwampRigLyingObjectContainer
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class SwampRigLyingObjectContainer : LyingObjectContainer
    {
        [SerializeField]
        private Animator Animator;
        [SerializeField]
        private MeshFilter[] CargoKeepers;
        [SerializeField]
        private Mesh[] CargoMeshes;
        [SerializeField]
        private Transform MineBoxShowHolder;
        [SerializeField]
        private ParticleSystem DropResourceParticles;
        [SerializeField]
        private ParticleSystem DropDirtParticles;
        [SerializeField]
        private ParticleSystem DustResourcesParticles;
        [SerializeField]
        private ParticleSystem DustDirtParticles;
        [SerializeField]
        private GameObject Box;
        [SerializeField]
        private GameObject BoxFillFew;
        [SerializeField]
        private GameObject BoxFillHalf;
        [SerializeField]
        private GameObject BoxFillFull;
        private int _counter;
        private static readonly int DrillSpeed = Animator.StringToHash("DrillSpeed");

        // PORTED_RVA: 0x4af1680
        public void StartMiningAnimation()
        {
            Animator.SetFloat(DrillSpeed, 1f);
        }

        // PORTED_RVA: 0x4af16f4
        public void StopMiningAnimation()
        {
            Animator.SetFloat(DrillSpeed, 0f);
            StopAllVFX();
        }

        // PORTED_RVA: 0x4af17c0
        public void SetMineProgress(double percent)
        {
            if (percent > 0.99)
            {
                Box.SetActive(true);
                BoxFillFew.SetActive(false);
                BoxFillHalf.SetActive(false);
                BoxFillFull.SetActive(true);
            }
            else if (percent > 0.6)
            {
                Box.SetActive(true);
                BoxFillFew.SetActive(false);
                BoxFillHalf.SetActive(true);
                BoxFillFull.SetActive(false);
            }
            else if (percent > 0.3)
            {
                Box.SetActive(true);
                BoxFillFew.SetActive(true);
                BoxFillHalf.SetActive(false);
                BoxFillFull.SetActive(false);
            }
            else
            {
                Box.SetActive(true);
                BoxFillFew.SetActive(false);
                BoxFillHalf.SetActive(false);
                BoxFillFull.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4af18f4
        public void HideBox()
        {
            Box.SetActive(false);
        }

        // PORTED_RVA: 0x4af1910
        private void StartAnimation()
        {
            for (int i = CargoKeepers.Length - 1; i > 0; i--)
            {
                CargoKeepers[i].sharedMesh = CargoKeepers[i - 1].sharedMesh;
            }
            CargoKeepers[0].sharedMesh = CargoMeshes[Random.Range(0, CargoMeshes.Length)];
            PlayVFX();
        }

        // PORTED_RVA: 0x4af19fc
        private void PlayVFX()
        {
            if (_counter < CargoKeepers.Length - 1)
            {
                if (_counter == 0)
                {
                    _counter = 1;
                    return;
                }
                DropDirtParticles.Play();
                DustDirtParticles.Play();
                _counter++;
            }
            else
            {
                DropResourceParticles.Play();
                DustResourcesParticles.Play(true);
            }
        }

        // PORTED_RVA: 0x4af1770
        private void StopAllVFX()
        {
            DropDirtParticles.Stop();
            DustDirtParticles.Stop();
            DropResourceParticles.Stop();
            DustResourcesParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        // PORTED_RVA: 0x4af1a88
        public SwampRigLyingObjectContainer()
        {
        }
    }
}
