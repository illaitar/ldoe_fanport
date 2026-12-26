// PORTED_CLASS: Assets.Core.Game.Battle.Builder.WorkbenchProductionContainer
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Battle.Location.Generation;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Battle.Builder
{
    public sealed class WorkbenchProductionContainer : WorkbenchStructureContainer
    {
        public enum ProductionViewMode
        {
            CombinedMaterialSlots = 0,
            StateElement = 1,
        }

        public enum ProductionState
        {
            Empty = 0,
            Growing = 1,
            Grown = 2,
        }

        [Space]
        [SerializeField]
        private ProductionViewMode _viewMode;
        [Header("State Element")]
        [SerializeField]
        private StateElementBase _productionViewState;
        [Header("Combined Material Slots")]
        public GameObject ParentObject;
        public Transform ParentTransform;
        public List<RawMaterialPrefab> RawMaterialPrefabs;
        public int SlotsCount;
        public Vector2 RandomRotation;
        [Range(0f, 1f)]
        public float RandomShift;
        [Space]
        public List<WorkbenchRawMaterialState> RawMaterialsStates;
        [Space]
        public bool SimplePosition;
        public List<WorkbenchGardenBed> GardenBeds;
        private IReadOnlyList<WorkbenchRawMaterialSlot> _rawMaterialSlots;
        private Coroutine _recombineRoutine;

        // PORTED_RVA: 0x4c57a7c
        public void UpdateProductionState(int inputCount, int outputCount, string stackId, Action onRecombine = null)
        {
            if (_viewMode == ProductionViewMode.StateElement)
            {
                SetProductionState(GetSlotState(0, inputCount, outputCount));
                return;
            }

            if (_rawMaterialSlots == null)
            {
                _rawMaterialSlots = PrepareRawMaterialSlots();
            }

            for (int i = 0; i < _rawMaterialSlots.Count; i++)
            {
                UpdateCombinedMaterialSlot(stackId, _rawMaterialSlots[i], GetSlotState(i, inputCount, outputCount));
            }

            StartRecombine(GetRawMaterialPrefab(stackId), onRecombine);

            static ProductionState GetSlotState(int slotIndex, int input, int output)
            {
                if (slotIndex < output)
                {
                    return ProductionState.Grown;
                }

                return slotIndex < output + input ? ProductionState.Growing : ProductionState.Empty;
            }
        }

        // PORTED_RVA: 0x4c58424
        public void ResetProductionState()
        {
            StopRecombine();
            if (_viewMode == ProductionViewMode.StateElement)
            {
                SetProductionState(ProductionState.Empty);
                return;
            }

            if (ParentObject != null)
            {
                UnityEngine.Object.Destroy(ParentObject.GetComponent<MeshFilter>().sharedMesh);
            }
        }

        // PORTED_RVA: 0x4c57ca0
        private void SetProductionState(ProductionState state)
        {
            if (_productionViewState != null)
            {
                _productionViewState.State = (int)state;
            }
        }

        // PORTED_RVA: 0x4c58350
        private void StartRecombine(RawMaterialPrefab rawMaterialPrefab, Action onRecombine = null)
        {
            StopRecombine();
            var material = rawMaterialPrefab != null ? rawMaterialPrefab.Material : null;
            _recombineRoutine = StartCoroutine(RecombineMesh());

            IEnumerator RecombineMesh()
            {
                yield return new WaitForEndOfFrame();
                yield return new WaitForEndOfFrame();
                ProceduralHelper.CombineMesh(ParentObject, false);
                if (material != null)
                {
                    ParentObject.GetComponent<MeshRenderer>().material = material;
                }

                onRecombine?.Invoke();
                _recombineRoutine = null;
            }
        }

        // PORTED_RVA: 0x4c58514
        private void StopRecombine()
        {
            if (_recombineRoutine != null)
            {
                StopCoroutine(_recombineRoutine);
                _recombineRoutine = null;
            }
        }

        // PORTED_RVA: 0x4c57edc
        private void UpdateCombinedMaterialSlot(string rawMaterialId, WorkbenchRawMaterialSlot rawMaterialSlot, ProductionState productionState)
        {
            if ((int)productionState >= RawMaterialsStates.Count)
            {
                return;
            }

            var state = RawMaterialsStates[(int)productionState];
            if (!state.Active)
            {
                UnityEngine.Object.Destroy(rawMaterialSlot.Instance);
            }
            else if (rawMaterialSlot.Instance == null || rawMaterialSlot.InstanceId != rawMaterialId)
            {
                UnityEngine.Object.Destroy(rawMaterialSlot.Instance);
                var rawMaterialPrefab = GetRawMaterialPrefab(rawMaterialId);
                if (rawMaterialPrefab != null)
                {
                    rawMaterialSlot.Instance = UnityEngine.Object.Instantiate(rawMaterialPrefab.Prefab, ParentTransform);
                    rawMaterialSlot.InstanceTransform = rawMaterialSlot.Instance.transform;
                    rawMaterialSlot.InstanceScale = rawMaterialSlot.InstanceTransform.localScale;
                }

                rawMaterialSlot.InstanceId = rawMaterialId;
            }

            if (rawMaterialSlot.Instance != null)
            {
                rawMaterialSlot.InstanceTransform.localPosition = rawMaterialSlot.Position + state.Position - RotatorController.Transform.localPosition;
                rawMaterialSlot.InstanceTransform.localRotation = Quaternion.Euler(rawMaterialSlot.Rotation + state.Rotation);
                rawMaterialSlot.InstanceTransform.localScale = MultiplyVectors(rawMaterialSlot.InstanceScale, state.Scale);
            }

            static Vector3 MultiplyVectors(Vector3 a, Vector3 b)
            {
                return new Vector3(a.x * b.x, a.y * b.y, a.z * b.z);
            }
        }

        // PORTED_RVA: 0x4c57d3c
        private IReadOnlyList<WorkbenchRawMaterialSlot> PrepareRawMaterialSlots()
        {
            var result = new List<WorkbenchRawMaterialSlot>(SlotsCount);
            for (int i = 0; i < SlotsCount; i++)
            {
                var pos = GetStatePosition(RandomShift, i, SlotsCount, SimplePosition);
                var rot = GetStateRotation(RandomRotation);
                result.Add(new WorkbenchRawMaterialSlot(pos, rot));
            }

            return result;

            Vector3 GetStatePosition(float randomShift, int index, int count, bool gardenBedsSimplePosition)
            {
                if (gardenBedsSimplePosition)
                {
                    return GardenBeds[index].Transform.position;
                }

                float totalLength = 0f;
                foreach (var bed in GardenBeds)
                {
                    totalLength += bed.Length;
                }

                float step = totalLength / count;
                float freeSpace = step * randomShift;
                var position = GardenBeds[0].GetPosition(0f, freeSpace);
                float targetPos = step * index;
                float current = 0f;
                foreach (var bed in GardenBeds)
                {
                    if (current <= targetPos && current + bed.Length > targetPos)
                    {
                        position = bed.GetPosition(targetPos - current, freeSpace);
                        break;
                    }

                    current += bed.Length;
                }

                return position;
            }

            static Vector3 GetStateRotation(Vector2 randomRotation)
            {
                return new Vector3(0f, UnityEngine.Random.Range(randomRotation.x, randomRotation.y), 0f);
            }
        }

        // PORTED_RVA: 0x4c581f8
        private RawMaterialPrefab GetRawMaterialPrefab(string rawMaterialId)
        {
            foreach (var rawMaterialPrefab in RawMaterialPrefabs)
            {
                if (rawMaterialPrefab.Id == rawMaterialId)
                {
                    return rawMaterialPrefab;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x4c58934
        public override void ShowPreviewState(GameManager manager, string workbench)
        {
            base.ShowPreviewState(manager, workbench);
            if (!manager.References.Workbenches.TryGetValue(workbench, out var description))
            {
                return;
            }

            if (description.Recipes == null)
            {
                return;
            }

            var firstRecipeKey = description.Recipes.Keys.First();
            var recipe = manager.References.WorkbenchRecipes[firstRecipeKey];
            int count = SlotsCount < 2 ? 1 : SlotsCount;
            UpdateProductionState(0, count, recipe.RewardStack.Item1, UpdatePreviewProductionMaterial);

            void UpdatePreviewProductionMaterial()
            {
                if (ParentObject == null)
                {
                    return;
                }

                var meshRenderer = ParentObject.GetComponent<MeshRenderer>();
                if (meshRenderer == null)
                {
                    return;
                }

                var shader = GameManager.Instance.LoadManager.GetLoader(LoaderType.Other).Get<Shader>("shader_CharacterUI");
                meshRenderer.material.shader = shader;
            }
        }

        // PORTED_RVA: 0x4c58c64
        public override void HidePreviewState()
        {
            base.HidePreviewState();
            ResetProductionState();
        }

        // PORTED_RVA: 0x4c58c80
        public WorkbenchProductionContainer()
        {
            RawMaterialPrefabs = new List<RawMaterialPrefab>();
            RawMaterialsStates = new List<WorkbenchRawMaterialState>();
            GardenBeds = new List<WorkbenchGardenBed>();
        }
    }
}
