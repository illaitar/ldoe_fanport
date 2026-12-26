// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UseGeneratorPlacerLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.BunkerBravo;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.DragBoxObjects.Views;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UseGeneratorPlacerLocationActionView : LocationActionView<UseGeneratorPlacerLocationAction, SimpleLocationActionViewDescription>
    {
        private readonly BunkerBravoGeneratorPlacerContainer _container;

        // PORTED_RVA: 0x465ef54
        public UseGeneratorPlacerLocationActionView(GameManager manager, BattleController battleController, UseGeneratorPlacerLocationAction action)
            : base(manager, battleController, action)
        {
            Action.DelayComplete += OnDelayComplete;
            _container = (BunkerBravoGeneratorPlacerContainer)battleController.LocationController.ObjectsCollection.GetLyingLocationObjectPair((LocationObjectModel)Action.Target).Value.Container;
        }

        // PORTED_RVA: 0x465f1cc
        private void OnDelayComplete()
        {
            ResourceComponentDescription resourceComp = Action.Pallet.Description.Components.Get<ResourceComponentDescription>("location_resource");
            IResource locationResource = BattleController.Location.Resources.Get<IResource>(resourceComp.GetResourceId());
            List<string> associationKeys = Manager.References.ContentViews[Action.Pallet.Description.Id].ParamsNode.GetStringList("association_keys");
            DragBoxObjectView dragBoxView = Manager.References.DragBoxObjectViews[associationKeys[(int)locationResource.GetAmount()]];
            Manager.SoundManager.PlaySound(dragBoxView.DropSound);
            Action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x465f50c
        private void OnUpdate(double obj)
        {
            _container.SetProgress((float)Action.Progress);
        }

        // PORTED_RVA: 0x465f564
        protected override void OnActionComplete(ILocationAction action)
        {
            Unsubscribe();
        }

        // PORTED_RVA: 0x465f568
        private void Unsubscribe()
        {
            Action.DelayComplete -= OnDelayComplete;
            Action.OnUpdate -= OnUpdate;
        }

        // PORTED_RVA: 0x465f67c
        protected override void OnDispose()
        {
            Unsubscribe();
        }
    }
}
