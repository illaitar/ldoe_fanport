// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LootObjectMapRadiusComponentController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class LootObjectMapRadiusComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.MapRadiusComponentController
    {
        private readonly global::Assets.Core.Models.LootObjects.LootObjectModel _lootObjectModel;

        // PORTED_RVA: 0x4b10e6c
        public LootObjectMapRadiusComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.MapRadiusComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _lootObjectModel = (global::Assets.Core.Models.LootObjects.LootObjectModel)locationObject;
        }

        // PORTED_RVA: 0x4b10fec
        protected override void OnInit()
        {
            base.OnInit();
            _lootObjectModel.UnlockModel.OnChanged += OnUnlockModelChanged;
        }

        // PORTED_RVA: 0x4b112d0
        protected override bool Check()
        {
            if (_lootObjectModel.UnlockModel.IsUnlocked)
            {
                return false;
            }
            return base.Check();
        }

        // PORTED_RVA: 0x4b113e4
        private void OnUnlockModelChanged(bool state)
        {
            UpdateMinimapIconVisible();
        }

        // PORTED_RVA: 0x4b114dc
        protected override void OnDispose()
        {
            if (_lootObjectModel != null)
            {
                _lootObjectModel.UnlockModel.OnChanged -= OnUnlockModelChanged;
            }
            base.OnDispose();
        }
    }
}
