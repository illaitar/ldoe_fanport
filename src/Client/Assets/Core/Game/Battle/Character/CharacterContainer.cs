// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;
using Assets.Core.Game.Battle.Location;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Battle.Character
{
    public class CharacterContainer : MonoBehaviour, ILocationObjectContainer
    {
        public Transform NameTransform;
        public TextMeshPro TextName;
        public GameObject TextNameGameObject;
        public Transform NeckTransform;
        public Transform Transfrom;
        public Transform DeathTransfrom;
        public Transform HitTransfrom;
        public SkinnedMeshRenderer MeshRenderer;
        public List<Renderer> Renderers;
        public List<Renderer> AdditionalDissolveRenderers;
        public CharacterSkinSwitcher SkinSwitcher;
        public Animator Animator;
        public CharacterAnimatorController AnimatorController;
        public UnityEngine.CharacterController CharacterMove;
        public UseMarckController UseMarckController;
        public EnemyMarckController EnemyMarckController;
        public DoorTriggerController DoorTriggerController;
        public GameObject CharacterTrigger;
        [Space]
        public GameObject MiniMapIconLive;
        public GameObject MiniMapIconLoot;
        public GameObject MiniMapIconTombstone;
        [HideInInspector]
        public GameObject MiniMapIconCustom;
        [Space]
        public GameObject BlueprintObject;
        public Animator BlueprintAnimator;
        public float BlueprintDisableTime;
        [Space]
        public CapsuleCollider UseCollider;
        public Collider DecorPhysicsCollider;
        [Space]
        public bool CombineBodyMesh;
        public bool CombineBodyTexture;
        [Space]
        public SfxInstanceController BloodSfx;
        public SfxInstanceController AttackSplashSfx;
        public SfxInstanceController DeathSplashSfx;
        [Space]
        public Transform UrineSfxTransform;
        public SfxInstanceController UrineSfx;
        public SfxInstanceController WaterUrineSfx;
        public SfxInstanceController StinkSfx;
        public SfxInstanceController BreathSfx;
        [Space]
        public CommandBufferPixelate UrinePixelate;
        public List<SfxInstanceController> FxPlaces;
        [Space]
        public Material EliteMaterial;
        public List<PhysicalCollisionController> PhysicalCollisionControllers;
        public RuntimeAnimatorController CommonAnimatorController;
        public RuntimeAnimatorController BikeAnimatorController;
        [Space]
        public Collider[] ResourceCheckers;
        public float UseRadius;
        public StateElementBase CharacterViewStates;
        [Space]
        [SerializeField]
        private List<CharacterPoint> _characterPoints;
        private readonly float _gravity;

        public Collider[] ObjectResourceCheckers
        {
            // PORTED_RVA: 0x4ba3764
            get => ResourceCheckers;
        }

        // PORTED_RVA: 0x4ba376c
        public Bounds GetBounds()
        {
            if (CharacterMove == null)
            {
                return new Bounds(Vector3.zero, new Vector3(0.6f, 1.5f, 0.6f));
            }
            return CharacterMove.bounds;
        }

        // PORTED_RVA: 0x4ba3870
        public Transform GetTransform()
        {
            return Transfrom;
        }

        // PORTED_RVA: 0x4ba3878
        public Transform GetHpBarTransform()
        {
            return Transfrom;
        }

        // PORTED_RVA: 0x4ba3880
        public void SetVisible(bool state)
        {
        }

        // PORTED_RVA: 0x4ba3884
        public void Init(string id, Vector3 position, Vector3 rotation, string scenario, string pointOfInterestId)
        {
        }

        // PORTED_RVA: 0x4ba3888
        public void SetCharacterMoveActive(bool state)
        {
            if (CharacterMove != null && CharacterMove.enabled != state)
            {
                CharacterMove.enabled = state;
            }
        }

        // PORTED_RVA: 0x4ba3940
        public float GetRadius()
        {
            if (CharacterMove == null)
            {
                return 0.3f;
            }
            return CharacterMove.radius;
        }

        // PORTED_RVA: 0x4ba39cc
        public void Move(Vector3 delta)
        {
            if (CharacterMove != null)
            {
                delta.y -= _gravity * Time.deltaTime;
                CharacterMove.Move(delta);
            }
        }

        // PORTED_RVA: 0x4ba3a90
        public bool TryGetPoint(string id, out Transform point)
        {
            point = null;
            for (int i = 0; i < _characterPoints.Count; i++)
            {
                CharacterPoint characterPoint = _characterPoints[i];
                if (characterPoint.Key == id && characterPoint.Point != null)
                {
                    point = characterPoint.Point;
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x4ba3bb0
        private void Reset()
        {
            NameTransform = GetComponentInChildren<RectTransform>();
            TextName = NameTransform.gameObject.GetComponent<TextMeshPro>();
            TextNameGameObject = NameTransform.gameObject;
            Transfrom = transform;
            DeathTransfrom = transform.FindObject("M_spine_2_jnt");
            NeckTransform = transform.FindObject("M_head_2_jnt");
            HitTransfrom = transform.FindObject("M_neck_jnt");
            MeshRenderer = GetComponentInChildren<SkinnedMeshRenderer>();
            Renderers = new List<Renderer>(new SkinnedMeshRenderer[] { MeshRenderer });
            Animator = GetComponentInChildren<Animator>();
            AnimatorController = GetComponent<CharacterAnimatorController>();
            CharacterMove = GetComponent<UnityEngine.CharacterController>();
            UseMarckController = GetComponentInChildren<UseMarckController>();
            EnemyMarckController = GetComponentInChildren<EnemyMarckController>();
            DoorTriggerController = GetComponentInChildren<DoorTriggerController>();
            CharacterTrigger = DoorTriggerController?.gameObject;
            MiniMapIconLive = transform.Find("Prefab_Minimap_Enemy").gameObject;
            MiniMapIconLoot = transform.Find("Prefab_Minimap_Enemy_Corpse").gameObject;
            MiniMapIconTombstone = transform.Find("Prefab_Minimap_Player_Corpse").gameObject;
            CapsuleCollider[] colliders = GetComponentsInChildren<CapsuleCollider>();
            for (int i = 0; i < colliders.Length; i++)
            {
                CapsuleCollider collider = colliders[i];
                if (collider.gameObject.layer == LayerMask.NameToLayer("UseTarget"))
                {
                    UseCollider = collider;
                }
                if (collider.gameObject.layer == LayerMask.NameToLayer("DecorPhysics"))
                {
                    DecorPhysicsCollider = collider;
                }
            }
            BloodSfx = GetComponentInChildren<SfxInstanceController>();
            PhysicalCollisionControllers = new List<PhysicalCollisionController>();
            if (TryGetComponent(out PhysicalCollisionController controller))
            {
                PhysicalCollisionControllers.Add(controller);
            }
        }

        // PORTED_RVA: 0x4ba36b8
        public CharacterContainer()
        {
            BlueprintDisableTime = 1f;
            CombineBodyMesh = true;
            CombineBodyTexture = true;
            _characterPoints = new List<CharacterPoint>();
            _gravity = 9.81f;
        }

        // PORTED_RVA: 0x4ba42b8
        Coroutine ILocationObjectContainer.StartCoroutine(IEnumerator routine)
        {
            return StartCoroutine(routine);
        }

        // PORTED_RVA: 0x4ba42c0
        void ILocationObjectContainer.StopCoroutine(Coroutine routine)
        {
            StopCoroutine(routine);
        }

        // PORTED_RVA: 0x4ba42c8
        void ILocationObjectContainer.StopCoroutine(IEnumerator routine)
        {
            StopCoroutine(routine);
        }
    }
}
