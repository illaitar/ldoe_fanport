// PORTED_CLASS: Assets.Core.Models.Builder.Building.MultiWorkbenchFurnitureBuilding
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.Entity;
using Assets.Core.Models.TsNow;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class MultiWorkbenchFurnitureBuilding : FurnitureBuilding<MultiWorkbenchFurnitureBuildingDescription>
    {
        private readonly List<IWorkbench> _workbenches;
        private readonly List<IRequirementObserver> _recipesObservers;

        // PORTED_RVA: 0x5eeeee0
        public IReadOnlyList<IWorkbench> Workbenches => _workbenches;

        // PORTED_RVA: 0x5eeeee8
        public override bool NeedConfirmBeforeRemove => CheckAnyWorkbenchNeedConfirm();

        // PORTED_RVA: 0x5eef094
        public MultiWorkbenchFurnitureBuilding(string id, EntityContext context, MultiWorkbenchFurnitureBuildingDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(id, context, description, initNode)
        {
            List<string> workbenchIds = description.WorkbenchIds;
            IList<IDictionary<string, object>> workbenchNodes = initNode.GetNodeList("workbenches");
            _workbenches = new List<IWorkbench>(workbenchIds.Count);
            _recipesObservers = new List<IRequirementObserver>();
            for (int i = 0; i < workbenchIds.Count; i++)
            {
                IWorkbenchDescription workbenchDescription = context.References.Workbenches[workbenchIds[i]];
                IDictionary<string, object> workbenchInitNode = i < workbenchNodes.Count ? workbenchNodes[i] : EmptyRaw.Default;
                IWorkbench workbench = FactoryManager.Factory.Build<IWorkbench>(workbenchDescription.Type, Guid, Context, workbenchDescription, tsNow, workbenchInitNode);
                if (workbench is MultiCatHouseWorkbench multiCatHouseWorkbench)
                {
                    multiCatHouseWorkbench.SetWorkbenchIndex(i);
                }

                _workbenches.Add(workbench);
                AddProperty("workbench_" + i, workbench);
            }
        }

        // PORTED_RVA: 0x5eef748
        protected override async void OnInitOnLocation()
        {
            WorkbenchesDetach();
            WorkbenchesAttach();
            foreach (IWorkbench workbench in _workbenches)
            {
                await workbench.SyncRecipe();
                workbench.UpdateRecipe();
            }
        }

        // PORTED_RVA: 0x5eef7f4
        private void WorkbenchesAttach()
        {
            foreach (IWorkbench workbench in _workbenches)
            {
                workbench.Attach();
                workbench.Changed += OnWorkbenchChanged;
                workbench.Started += OnWorkbenchStarted;
                workbench.Stopped += OnWorkbenchStopped;
            }

            BuildingCommunications.Changed += OnWorkbenchCommunicationChanged;
            BuildRecipesObservers();
        }

        // PORTED_RVA: 0x5ef0780
        private void WorkbenchesDetach()
        {
            foreach (IWorkbench workbench in _workbenches)
            {
                workbench.Detach();
                workbench.Changed -= OnWorkbenchChanged;
                workbench.Started -= OnWorkbenchStarted;
                workbench.Stopped -= OnWorkbenchStopped;
            }

            BuildingCommunications.Changed -= OnWorkbenchCommunicationChanged;
            ClearObservers();
        }

        // PORTED_RVA: 0x5eefc58
        private void BuildRecipesObservers()
        {
            foreach (IWorkbench workbench in _workbenches)
            {
                foreach (string recipeId in workbench.Description.Recipes.Keys)
                {
                    IWorkbenchRecipeDescription recipeDescription = Context.References.WorkbenchRecipes[recipeId];
                    if (string.IsNullOrEmpty(recipeDescription.WorkRequirementId))
                    {
                        continue;
                    }

                    DomainSpecificLanguage.Requirement.IRequirement requirement = Context.References.Requirements[recipeDescription.WorkRequirementId].Requirement;
                    IRequirementObserver observer = FactoryManager.Factory.Build<IRequirementObserver>(requirement.Type, Context.Player, requirement);
                    observer.Changed += OnRecipeObserverChanged;
                    observer.Attach();
                    _recipesObservers.Add(observer);
                }
            }
        }

        // PORTED_RVA: 0x5ef0bec
        private void ClearObservers()
        {
            foreach (IRequirementObserver observer in _recipesObservers)
            {
                observer.Changed -= OnRecipeObserverChanged;
                observer.Detach();
            }

            _recipesObservers.Clear();
        }

        // PORTED_RVA: 0x5ef0e88
        private void OnRecipeObserverChanged(IRequirementObserver observer)
        {
            foreach (IWorkbench workbench in _workbenches)
            {
                if (!workbench.Working)
                {
                    workbench.UpdateRecipe();
                }
            }
        }

        // PORTED_RVA: 0x5ef109c
        private void OnWorkbenchCommunicationChanged(BuildingCommunications.BuildingCommunications communications)
        {
            foreach (IWorkbench workbench in _workbenches)
            {
                workbench.UpdateRecipe();
            }
        }

        // PORTED_RVA: 0x5ef123c
        private void OnWorkbenchStopped(IWorkbench workbench)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x5ef1284
        private void OnWorkbenchStarted(IWorkbench workbench)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x5ef12cc
        private void OnWorkbenchChanged(IWorkbench workbench)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x5ef1314
        public override bool CheckNothingInside()
        {
            foreach (IWorkbench workbench in _workbenches)
            {
                if (!workbench.IsEmpty())
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x5ef14c8
        public override void CreationInit()
        {
            foreach (IWorkbench workbench in _workbenches)
            {
                workbench.CreationInit();
            }
        }

        // PORTED_RVA: 0x5ef1668
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            SerializeMultiWorkbenchFurniture(writer);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5ef1774
        private void SerializeMultiWorkbenchFurniture(ISerializeWriter writer)
        {
            SerializeRotation(writer);
            writer.NextValue();
            SerializeCoords(writer);
            writer.NextValue();
            writer.WriteKey("workbenches");
            writer.WriteArrayStart();
            for (int i = 0; i < _workbenches.Count; i++)
            {
                if (i != 0)
                {
                    writer.NextValue();
                }

                writer.WriteValue(_workbenches[i]);
            }

            writer.WriteArrayEnd();
        }

        // PORTED_RVA: 0x5eeeeec
        private bool CheckAnyWorkbenchNeedConfirm()
        {
            foreach (IWorkbench workbench in _workbenches)
            {
                if (workbench.NeedConfirmBeforeRemove)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
