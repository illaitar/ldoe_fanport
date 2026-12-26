// PORTED_CLASS: Assets.Core.Models.Builder.Building.WorkbenchFurnitureBuilding
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Models.Builder.Building.BuildingCommunications;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.Entity;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Unlock;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class WorkbenchFurnitureBuilding : FurnitureBuilding<WorkbenchFurnitureBuildingDescription>
    {
        private readonly IWorkbench _workbench;
        private readonly List<IRequirementObserver> _recipesObservers;
        private readonly UnlockModel _unlockModel;

        // PORTED_RVA: 0x5ef6758
        public IWorkbench Workbench => _workbench;

        // PORTED_RVA: 0x5ef6760
        public override bool NeedConfirmBeforeRemove => _workbench.NeedConfirmBeforeRemove;

        // PORTED_RVA: 0x5eeb1fc
        public WorkbenchFurnitureBuilding(string id, EntityContext context, WorkbenchFurnitureBuildingDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(id, context, description, initNode)
        {
            IWorkbenchDescription workbenchDescr = context.References.Workbenches[description.WorkbenchId];
            _workbench = FactoryManager.Factory.Build<IWorkbench>(workbenchDescr.Type, Guid, Context, workbenchDescr, tsNow, initNode.TryGetNode("workbench"));
            _recipesObservers = new List<IRequirementObserver>(_workbench.Description.Recipes.Count);
            AddProperty("workbench", _workbench);
            if (description.LockDescriptions.Count == 0)
            {
                return;
            }
            _unlockModel = AddProperty("unlock", new UnlockModel(Context, description.LockDescriptions, initNode.TryGetNode("unlock")));
            _unlockModel.OnChanged += OnUnlockModelChanged;
        }

        // PORTED_RVA: 0x5ef6804
        protected override async void OnInitOnLocation()
        {
            WorkbenchDetach();
            WorkbenchAttach();
            await _workbench.SyncRecipe();
            _workbench.UpdateRecipe();
        }

        // PORTED_RVA: 0x5ef68ac
        private void WorkbenchAttach()
        {
            _workbench.Attach();
            _workbench.Changed += OnWorkbenchChanged;
            _workbench.Started += OnWorkbenchStarted;
            _workbench.Stopped += OnWorkbenchStopped;
            BuildingCommunications.Changed += OnWorkbenchCommunicationChanged;
            BuildRecipesObservers();
        }

        // PORTED_RVA: 0x5ef75bc
        private void WorkbenchDetach()
        {
            _workbench.Detach();
            _workbench.Changed -= OnWorkbenchChanged;
            _workbench.Started -= OnWorkbenchStarted;
            _workbench.Stopped -= OnWorkbenchStopped;
            BuildingCommunications.Changed -= OnWorkbenchCommunicationChanged;
            ClearObservers();
        }

        // PORTED_RVA: 0x5ef6c08
        private void BuildRecipesObservers()
        {
            foreach (string recipeId in _workbench.Description.Recipes.Keys)
            {
                IWorkbenchRecipeDescription recipeDescr = Context.References.WorkbenchRecipes[recipeId];
                if (string.IsNullOrEmpty(recipeDescr.WorkRequirementId))
                {
                    continue;
                }
                IRequirement requirement = Context.References.Requirements[recipeDescr.WorkRequirementId].Requirement;
                IRequirementObserver observer = FactoryManager.Factory.Build<IRequirementObserver>(requirement.Type, Context.Player, requirement);
                observer.Changed += OnRecipeObserverChanged;
                observer.Attach();
                _recipesObservers.Add(observer);
            }
        }

        // PORTED_RVA: 0x5ef7920
        private void ClearObservers()
        {
            foreach (IRequirementObserver observer in _recipesObservers)
            {
                observer.Changed -= OnRecipeObserverChanged;
                observer.Detach();
            }
            _recipesObservers.Clear();
        }

        // PORTED_RVA: 0x5ef7bbc
        private void OnRecipeObserverChanged(IRequirementObserver observer)
        {
            if (!_workbench.Working)
            {
                _workbench.UpdateRecipe();
            }
        }

        // PORTED_RVA: 0x5ef7cd4
        private void OnWorkbenchCommunicationChanged(BuildingCommunications.BuildingCommunications communications)
        {
            _workbench.UpdateRecipe();
        }

        // PORTED_RVA: 0x5ef7d78
        private void OnWorkbenchStopped(IWorkbench workbench)
        {
            _innerDescription.StopWorkbenchReward.Award(this, Context.Arguments);
        }

        // PORTED_RVA: 0x5ef7e40
        private void OnWorkbenchStarted(IWorkbench workbench)
        {
            _innerDescription.StartWorkbenchReward.Award(this, Context.Arguments);
        }

        // PORTED_RVA: 0x5ef7f08
        private void OnWorkbenchChanged(IWorkbench workbench)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x5ef7f50
        private void OnUnlockModelChanged(bool state)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x5ef7f98
        public override bool CheckNothingInside()
        {
            return _workbench.IsEmpty();
        }

        // PORTED_RVA: 0x5ef803c
        public override void CreationInit()
        {
            _workbench.CreationInit();
        }

        // PORTED_RVA: 0x5ef80e0
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            SerializeWorkbenchFurniture(writer);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5eebae4
        protected void SerializeWorkbenchFurniture(ISerializeWriter writer)
        {
            SerializeRotation(writer);
            writer.NextValue();
            SerializeCoords(writer);
            writer.NextValue();
            writer.WriteKeyValue("workbench", _workbench);
            if (_unlockModel != null)
            {
                writer.NextValue();
                writer.WriteKeyValue("unlock", _unlockModel);
            }
        }
    }
}
