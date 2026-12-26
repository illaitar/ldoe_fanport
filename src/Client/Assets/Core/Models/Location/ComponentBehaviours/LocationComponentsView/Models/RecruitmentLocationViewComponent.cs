// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models.RecruitmentLocationViewComponent
using System;
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.Context;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Descriptions;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models
{
    public class RecruitmentLocationViewComponent : LocationComponentViewBase<SimpleLocationComponentViewDescription>
    {
        private readonly Queue<RecruitItem> _recruits;
        private readonly HashSet<IBuilding> _buildings;
        private readonly HashSet<SettlersItem> _settlers;

        // PORTED_RVA: 0x5d2dda0
        // PORTED_RVA: 0x5d2de3c
        public event Action RecruitAdded;

        // PORTED_RVA: 0x5d2ded8
        // PORTED_RVA: 0x5d2df88
        public event Action<SettlersItem> SettlerAdded;

        // PORTED_RVA: 0x5d2e038
        // PORTED_RVA: 0x5d2e0e8
        public event Action<SettlersItem> SettlerRemoved;

        // PORTED_RVA: 0x5d2e198
        // PORTED_RVA: 0x5d2e248
        public event Action<IBuilding> BuildingAdded;

        // PORTED_RVA: 0x5d2e2f8
        // PORTED_RVA: 0x5d2e3a8
        public event Action<IBuilding> BuildingRemoved;

        // PORTED_RVA: 0x5d2e458
        public bool HasRecruits => _recruits.Count > 0;

        // PORTED_RVA: 0x5d2e4a8
        public RecruitmentLocationViewComponent(SimpleLocationComponentViewDescription description, LocationModelView locationView)
            : base(description, locationView)
        {
            _recruits = new Queue<RecruitItem>();
            _buildings = new HashSet<IBuilding>();
            _settlers = new HashSet<SettlersItem>();
        }

        // PORTED_RVA: 0x5d2e604
        public void AddJobQuery(IBuilding building, SettlersItem settler)
        {
            _recruits.Enqueue(new RecruitItem { JobBuilding = building, Settler = settler });
            RecruitAdded?.Invoke();
        }

        // PORTED_RVA: 0x5d2e6b4
        public void AddWorkerBuilding(IBuilding building)
        {
            _buildings.Add(building);
            BuildingAdded?.Invoke(building);
        }

        // PORTED_RVA: 0x5d2e734
        public void RemoveWorkerBuilding(IBuilding building)
        {
            _buildings.Remove(building);
            BuildingRemoved?.Invoke(building);
        }

        // PORTED_RVA: 0x5d2e7b4
        public void AddSettler(SettlersItem settler)
        {
            _settlers.Add(settler);
            SettlerAdded?.Invoke(settler);
        }

        // PORTED_RVA: 0x5d2e834
        public void RemoveSettler(SettlersItem settler)
        {
            _settlers.Remove(settler);
            SettlerRemoved?.Invoke(settler);
        }

        // PORTED_RVA: 0x5d2e8b4
        public RecruitItem GetRecruit()
        {
            return _recruits.Dequeue();
        }

        // PORTED_RVA: 0x5d2e904
        public void Clear()
        {
            _recruits.Clear();
            _buildings.Clear();
        }
    }
}
