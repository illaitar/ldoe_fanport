// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models.LocationComponentViewBase`1
using System;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Descriptions;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models
{
    public abstract class LocationComponentViewBase<T> : ILocationComponentView where T : ILocationComponentViewDescription
    {
        // PORTED_RVA: 0x74579dc
        // PORTED_RVA: 0x7457a78
        public event Action Changed;

        // PORTED_RVA: 0x7457b14
        public T Description { get; }

        // PORTED_RVA: 0x7457b1c
        public LocationModelView Location { get; }

        // PORTED_RVA: 0x7457b24
        protected LocationComponentViewBase(T description, LocationModelView locationView)
        {
            Description = description;
            Location = locationView;
        }

        // PORTED_RVA: 0x7457b68
        public ILocationComponentViewDescription GetDescription()
        {
            return Description;
        }

        // PORTED_RVA: 0x7457b70
        protected void CallChanged()
        {
            Changed?.Invoke();
        }
    }
}
