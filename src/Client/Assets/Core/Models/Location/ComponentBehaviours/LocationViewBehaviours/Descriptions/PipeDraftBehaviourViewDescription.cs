// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions.PipeDraftBehaviourViewDescription
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Containers;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;
using Assets.Core.Manager;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions
{
    public class PipeDraftBehaviourViewDescription : LocationBehaviourViewDescriptionBase
    {
        private readonly string _pipeDraftLocationViewComponentId;
        private readonly string _pipeLocationViewComponentId;
        private readonly string _pipeDraftPrefabPath;

        // PORTED_RVA: 0x5d2147c
        public PipeDraftBehaviourViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _pipeDraftLocationViewComponentId = descrNode.GetString("vcid_pipe_draft", string.Empty);
            _pipeLocationViewComponentId = descrNode.GetString("vcid_pipes", string.Empty);
            _pipeDraftPrefabPath = descrNode.GetString("pipe_draft_prefab", string.Empty);
        }

        // PORTED_RVA: 0x5d21594
        private void DebugAddressables()
        {
        }

        // PORTED_RVA: 0x5d21598
        public override IEnumerable<string> GetComponentViewIds()
        {
            yield return _pipeDraftLocationViewComponentId;
            yield return _pipeLocationViewComponentId;
        }

        // PORTED_RVA: 0x5d2164c
        public PipeDraftLocationViewComponent GetDraftComponent(LocationModelView locationView)
        {
            return locationView.GetLocationViewComponent<PipeDraftLocationViewComponent>(_pipeDraftLocationViewComponentId);
        }

        // PORTED_RVA: 0x5d216a4
        public PipesLocationViewComponent GetPipesViewComponent(LocationModelView locationView)
        {
            return locationView.GetLocationViewComponent<PipesLocationViewComponent>(_pipeLocationViewComponentId);
        }

        // PORTED_RVA: 0x5d216fc
        public SupplyDraftBuildingContainer CreateDraftContainer(BattleController battleController)
        {
            SupplyDraftBuildingContainer prefab = battleController.Manager.LoadManager.GetLoader(LoaderType.Builder)
                .Get<GameObject>(_pipeDraftPrefabPath)
                .GetComponent<SupplyDraftBuildingContainer>();
            return Object.Instantiate(prefab, battleController.BuilderController.CachedTransform, false);
        }

        // PORTED_RVA: 0x5d217fc
        public SupplyDraftBuildingContainer DisposeDraftContainer(SupplyDraftBuildingContainer container)
        {
            Object.Destroy(container.gameObject);
            return null;
        }

        // PORTED_RVA: 0x5d21878
        public void ChangeEnable(PipeDraftLocationViewComponent draftComponent, SupplyDraftBuildingContainer draftContainer, PipesLocationViewComponent pipesLocationViewComponent)
        {
            if (draftComponent.Enable)
            {
                draftContainer.ShowDraft(draftComponent.Position, draftComponent.PipeType, draftComponent.DraftGrade, draftComponent.IsAvailable);
            }
            else
            {
                draftContainer.Hide();
            }
        }

        // PORTED_RVA: 0x5d21a0c
        public void ChangePosition(PipeDraftLocationViewComponent draftComponent, SupplyDraftBuildingContainer draftContainer)
        {
            draftContainer.ShowDraft(draftComponent.Position, draftComponent.PipeType, draftComponent.DraftGrade, draftComponent.IsAvailable);
        }

        // PORTED_RVA: 0x5d21a44
        public void ChangeType(PipeDraftLocationViewComponent draftComponent, SupplyDraftBuildingContainer draftContainer)
        {
            if (draftComponent.Enable)
            {
                draftContainer.Draw(draftComponent.PipeType, draftComponent.DraftGrade, draftComponent.IsAvailable);
            }
        }
    }
}
