// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions.SettlersViewManagerBehaviourViewDescription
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
    public class SettlersViewManagerBehaviourViewDescription : LocationBehaviourViewDescriptionBase
    {
        private readonly string _settlersViewComponentId;
        private readonly string _settlersManagementPrefabPath;
        private readonly Vector3 _anchorPosition;

        // PORTED_RVA: 0x5d23110
        public SettlersViewManagerBehaviourViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _settlersViewComponentId = descrNode.GetString("vcid_settlers", string.Empty);
            _settlersManagementPrefabPath = descrNode.GetString("settlers_management_prefab", string.Empty);
            _anchorPosition = descrNode.GetVector3("anchor_position", default(Vector3));
        }

        // PORTED_RVA: 0x5d2322c
        private void DebugAddressables()
        {
        }

        // PORTED_RVA: 0x5d23230
        public override IEnumerable<string> GetComponentViewIds()
        {
            yield return _settlersViewComponentId;
        }

        // PORTED_RVA: 0x5d232e4
        public SettlersLocationViewComponent GetSettlersLocationViewComponent(LocationModelView locationView)
        {
            return locationView.GetLocationViewComponent<SettlersLocationViewComponent>(_settlersViewComponentId);
        }

        // PORTED_RVA: 0x5d2333c
        public SettlersManagementContainer CreateSettlersViewContainer(BattleController battleController)
        {
            SettlersManagementContainer prefab = battleController.Manager.LoadManager.GetLoader(LoaderType.Builder)
                .Get<SettlersManagementContainer>(_settlersManagementPrefabPath);
            SettlersManagementContainer instance = Object.Instantiate(prefab, battleController.BattleUiController.Container.transform, false);
            instance.Transform.anchoredPosition = _anchorPosition;
            return instance;
        }

        // PORTED_RVA: 0x5d2344c
        public void UpdateViews(SettlersLocationViewComponent settlersViewComponent, SettlersManagementContainer viewContainer)
        {
            viewContainer.DrawIncoming(settlersViewComponent.Incoming);
            viewContainer.DrawBusy(settlersViewComponent.Busy);
        }
    }
}
