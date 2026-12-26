// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuilderStructureContainer
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Battle.Location;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Manager.StructureStorage;
using Core.Game.Battle.Builder;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Game.Battle.Builder
{
    public class BuilderStructureContainer : MonoBehaviour, IBuildingCommunicationContainer, ILocationObjectContainer
    {
        [Space]
        public GameObject GameObject;
        public Transform Transform;
        public BuilderRotationController RotatorController;
        public Transform UseTransform;
        public Collider Collider;
        public SphereCollider UseCollider;
        [Space]
        public BuilderCollider SelectorCollider;
        public Vector3 SelectorOffset;
        public Vector2 SelectorSize;
        [Space]
        public List<Renderer> Renderers;
        public bool InstantiateDefaultMaterial;
        public Material DefaultMaterial;
        public Material DraftAvailableMaterial;
        public Material DraftUnavailableMaterial;
        public Material DisabledMaterial;
        [Space]
        public GameObject SchemeObject;
        [Space]
        public BuilderHatchController HatchController;
        public Transform HatchTransform;
        public Collider HatchCollider;
        public NavMeshObstacle HatchObstacle;
        public Collider AttackCollider;
        public List<NavMeshObstacle> Obstacles;
        [Space]
        public GameObject MiniMapIconLive;
        [Space]
        public List<int> Rotations;
        [Space]
        public string SfxDestroyId;
        public BreakingFurnitureController BreakingController;
        [HideInInspector]
        public int RotationIndex;
        [Space]
        public List<PhysicalCollisionController> PhysicalCollisionControllers;
        [Space]
        public WallDamageController WallDamageController;
        [Space]
        [SerializeField]
        private StateElementBase _consumerCommunicationState;
        [SerializeField]
        private StateElementBase _producerCommunicationState;
        [Space]
        [SerializeField]
        private StateElementBase _viewState;
        [Space]
        [SerializeField]
        private List<StructurePoint> _structurePoints;

        // PORTED_RVA: 0x4c1991c
        // PORTED_RVA: 0x4c19924
        [field: SerializeField]
        public StructureElementObject StructureElementObject { get; private set; }

        // PORTED_RVA: 0x4c19934
        public Collider[] ObjectResourceCheckers => Array.Empty<Collider>();

        // PORTED_RVA: 0x4c199c8
        public Transform GetTransform()
        {
            return Transform;
        }

        // PORTED_RVA: 0x4c199d0
        public Transform GetHpBarTransform()
        {
            return UseTransform;
        }

        // PORTED_RVA: 0x4c199d8
        public void SetVisible(bool state)
        {
            if (GameObject != null)
            {
                GameObject.SetActive(state);
            }
        }

        // PORTED_RVA: 0x4c19a70
        public virtual void SetEmission(float value)
        {
            var block = new MaterialPropertyBlock();
            block.SetFloat("_EmitValue", value);
            foreach (var renderer in Renderers)
            {
                renderer.SetPropertyBlock(block);
            }
        }

        // PORTED_RVA: 0x4c19c0c
        public void ShowProductionEnabled()
        {
            if (_producerCommunicationState != null)
            {
                _producerCommunicationState.State = 1;
            }
        }

        // PORTED_RVA: 0x4c19c98
        public void ShowProductionDisabled()
        {
            if (_producerCommunicationState != null)
            {
                _producerCommunicationState.State = 0;
            }
        }

        // PORTED_RVA: 0x4c19d24
        public void ShowConsumptionEnabled()
        {
            if (_consumerCommunicationState != null)
            {
                _consumerCommunicationState.State = 1;
            }
        }

        // PORTED_RVA: 0x4c19db0
        public void ShowConsumptionDisabled()
        {
            if (_consumerCommunicationState != null)
            {
                _consumerCommunicationState.State = 0;
            }
        }

        // PORTED_RVA: 0x4c19e3c
        public void SetViewState(int state)
        {
            if (_viewState != null)
            {
                _viewState.State = state;
            }
        }

        // PORTED_RVA: 0x4c19ed8
        public IReadOnlyDictionary<string, Vector3> GetStructurePoints()
        {
            return _structurePoints.ToDictionary(point => point.Key, point => point.Point.position);
        }

        // PORTED_RVA: 0x4c1a070
        public virtual void ShowPreviewState(GameManager manager, string workbench)
        {
        }

        // PORTED_RVA: 0x4c1a074
        public virtual void HidePreviewState()
        {
        }

        // PORTED_RVA: 0x4c1a078
        public BuilderStructureContainer()
        {
            Renderers = new List<Renderer>();
            Obstacles = new List<NavMeshObstacle>();
            _structurePoints = new List<StructurePoint>();
        }

        // PORTED_RVA: 0x4c1a1a8
        Coroutine ILocationObjectContainer.StartCoroutine(IEnumerator routine)
        {
            return StartCoroutine(routine);
        }

        // PORTED_RVA: 0x4c1a1b0
        void ILocationObjectContainer.StopCoroutine(Coroutine routine)
        {
            StopCoroutine(routine);
        }

        // PORTED_RVA: 0x4c1a1b8
        void ILocationObjectContainer.StopCoroutine(IEnumerator routine)
        {
            StopCoroutine(routine);
        }
    }
}
