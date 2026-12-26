// PORTED_CLASS: Assets.Core.Game.Battle.Location.DogEnclosure.DogEnclosureViewContainer
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.DogEnclosure
{
    public class DogEnclosureViewContainer : MonoBehaviour
    {
        public GameObject GameObject;
        public Transform Transform;
        public Animator Animator;
        public SkinnedMeshRenderer Renderer;
        public Rigidbody Rigidbody;
        private readonly int _parameterMoveSpeed;
        private readonly int _parameterRotationSpeed;
        private float _animationMoveSpeedLerp;
        private float _animationRotationSpeedLerp;

        // PORTED_RVA: 0x4b71d14
        public float AnimationMoveSpeed { get; set; }

        // PORTED_RVA: 0x4b71d24
        public float AnimationRotationSpeed { get; set; }

        // PORTED_RVA: 0x4b71d34
        public DogEnclosureViewContainer()
        {
            _parameterMoveSpeed = Animator.StringToHash("MoveSpeed");
            _parameterRotationSpeed = Animator.StringToHash("RotationSpeed");
        }

        // PORTED_RVA: 0x4b7123c
        public void InitDogDraw(Transform parent, Transform spawnPoint)
        {
            GameObject.SetActive(true);
            Transform.SetParent(parent);
            Transform.position = spawnPoint.position;
            Transform.rotation = spawnPoint.rotation;
        }

        // PORTED_RVA: 0x4b71dc0
        public void SetMaterialProperties(MaterialPropertyBlock propertyBlock)
        {
            Renderer.SetPropertyBlock(propertyBlock);
        }

        // PORTED_RVA: 0x4b71dd8
        public void UpdateAnimatorSpeed()
        {
            _animationMoveSpeedLerp = Mathf.Lerp(_animationMoveSpeedLerp, AnimationMoveSpeed, Time.deltaTime * 5f);
            Animator.SetFloat(_parameterMoveSpeed, _animationMoveSpeedLerp);
            _animationRotationSpeedLerp = Mathf.Lerp(_animationRotationSpeedLerp, AnimationRotationSpeed, Time.deltaTime * 2.5f);
            Animator.SetFloat(_parameterRotationSpeed, _animationRotationSpeedLerp);
        }

        // PORTED_RVA: 0x4b71e98
        public void Destroy()
        {
            UnityEngine.Object.Destroy(GameObject);
        }
    }
}
