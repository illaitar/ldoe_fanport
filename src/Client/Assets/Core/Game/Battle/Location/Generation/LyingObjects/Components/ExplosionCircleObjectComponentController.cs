// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.ExplosionCircleObjectComponentController
using Assets.Core.Game.Battle.AreaField;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views;
using Assets.Core.Models.Location;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class ExplosionCircleObjectComponentController : LocationObjectModelComponentController<ExplosionCircleObjectComponent>, ITelegraphAbility
    {
        private bool _enableExplosive;
        private FloatProperty _timeProperty;
        private IAreaTelegraph _telegraph;
        private ISoundUnit _sound;

        // PORTED_RVA: 0x4b0b324
        public ExplosionCircleObjectComponentController(BattleContext context, ILocationObjectContainer container, LocationObjectModel locationObject, ExplosionCircleObjectComponent component)
            : base(context, container, locationObject, component)
        {
        }

        // PORTED_RVA: 0x4b0b39c
        protected override void OnInit()
        {
            _enableExplosive = ComponentDescription.Check(_context, _locationObject);
            if (_enableExplosive)
            {
                _timeProperty = _locationObject.GetProperty<FloatProperty>("time");
                _timeProperty.Changed += OnTimeChanged;
            }
        }

        // PORTED_RVA: 0x4b0b4a4
        private void OnTimeChanged(IProperty property)
        {
            if (_telegraph == null && _timeProperty.Value < ComponentDescription.Time)
            {
                InitTelegraph();
            }
        }

        // PORTED_RVA: 0x4b0b834
        protected override void OnDispose()
        {
            if (_enableExplosive)
            {
                _sound?.Stop();
                _timeProperty.Changed -= OnTimeChanged;
                _telegraph?.Dispose();
            }
        }

        // PORTED_RVA: 0x4b0b500
        public void InitTelegraph()
        {
            _telegraph = _context.ManagerModelView.CacheManager.Take<IAreaTelegraph>(CacheType.Object, "circle_area_field");
            LocationViewDescription viewDescr = _context.References.LocationsView[_context.LocationModel.Description.Id];
            string customConfig = viewDescr.Verticality == LocationViewDescription.VerticalityType.MultiFloor ? "circle_area_effect_swamp_config" : null;
            Vector3 pos = _locationObject.GetProperty<Vector3Property>("position").Value;
            _telegraph.Init(_context, pos, Vector3.zero, ComponentDescription.Time, ComponentDescription.Radius, 360f, null, customConfig);
            if (!string.IsNullOrEmpty(ComponentDescription.Sound))
            {
                _sound = GameManager.Instance.SoundManager.PlaySound(ComponentDescription.Sound, pos, true, 0f);
            }
        }
    }
}
