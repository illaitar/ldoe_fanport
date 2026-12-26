// PORTED_CLASS: Assets.Core.Game.Battle.Character.BehaviorCharacterAnimatorControllers.CryoBossBehaviorContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Assets.Core.Game.Battle.Character.BehaviorCharacterAnimatorControllers
{
    public class CryoBossBehaviorContainer : MonoBehaviour, ICharacterBehaviorEvent
    {
        public Animator Animator;
        public AssetReference AnimatorControllerSwitchToReference;
        public List<Rigidbody> IceCutsParts;
        public List<Rigidbody> ExplosionParts;
        public Vector2 IcePartsPushPower;
        public float SwitchAnimationTimeMultyplyer;
        public ParticleSystem IceCutsParticleSystem;
        public Transform BrokenBallon;
        public Transform WholeBallon;
        [Space]
        public CharacterAnimatorController AnimatorController;
        public Transform HitTransform;
        private List<GameObject> _trashGO;
        private int _hitsCount;
        private BehaviorCharacterAnimatorEvent _behaviorEvent;
        private Coroutine _coroutine;
        private AsyncOperationHandle<RuntimeAnimatorController> _animatorHandler;

        // PORTED_RVA: 0x4be35f8
        private void Awake()
        {
            _behaviorEvent = Animator.GetBehaviour<BehaviorCharacterAnimatorEvent>();
            _behaviorEvent.BehaviorEvent = this;
        }

        // PORTED_RVA: 0x4be3670
        public void DoEvent()
        {
            _hitsCount = Animator.GetInteger("HitCounts");
            if (_hitsCount > 0)
            {
                CutIceParts();
            }
        }

        // PORTED_RVA: 0x4be36e4
        private void CutIceParts()
        {
            int count = IceCutsParts.Count / _hitsCount;
            for (int i = 0; i < count; i++)
            {
                Rigidbody part = IceCutsParts[IceCutsParts.Count - 1];
                CutPart(part.gameObject);
                PushPartAndRemoveRB(part);
            }
            _hitsCount--;
            Animator.SetInteger("HitCounts", _hitsCount);
        }

        // PORTED_RVA: 0x4be37d0
        private void CutPart(GameObject iceCutsPart)
        {
            _trashGO.Add(iceCutsPart);
            iceCutsPart.transform.SetParent(null, true);
        }

        // PORTED_RVA: 0x4be389c
        private void PushPartAndRemoveRB(Rigidbody iceCutsPart)
        {
            IceCutsParticleSystem.Play();
            iceCutsPart.gameObject.SetActive(true);
            iceCutsPart.isKinematic = false;
            IceCutsParts.Remove(iceCutsPart);
            iceCutsPart.angularVelocity = Random.insideUnitSphere * 30f;
            iceCutsPart.AddForce(Random.insideUnitSphere * Random.Range(IcePartsPushPower.x, IcePartsPushPower.y));
        }

        // PORTED_RVA: 0x4be39a4
        private void IceExplosion()
        {
            BrokenBallon.localScale = Vector3.one;
            WholeBallon.localScale = Vector3.zero;
            foreach (Rigidbody part in ExplosionParts)
            {
                CutPart(part.gameObject);
                PushPartAndRemoveRB(part);
            }
        }

        // PORTED_RVA: 0x4be3b8c
        public async void SwitchAnimatorController()
        {
            IceExplosion();
            _animatorHandler = Addressables.LoadAssetAsync<RuntimeAnimatorController>(AnimatorControllerSwitchToReference);
            await _animatorHandler.Task.ContinueInMainThread();
            AnimatorController.SwitchAnimatorController(_animatorHandler.Result);
            AnimatorController.SpineTransform = HitTransform;
        }

        // PORTED_RVA: 0x4be3c34
        private void OnDestroy()
        {
            if (_animatorHandler.IsValid())
            {
                Addressables.Release(_animatorHandler);
            }
            foreach (GameObject go in _trashGO)
            {
                Object.Destroy(go);
            }
        }

        // PORTED_RVA: 0x4be3e10
        public CryoBossBehaviorContainer()
        {
            SwitchAnimationTimeMultyplyer = 3f;
            _trashGO = new List<GameObject>();
        }
    }
}
