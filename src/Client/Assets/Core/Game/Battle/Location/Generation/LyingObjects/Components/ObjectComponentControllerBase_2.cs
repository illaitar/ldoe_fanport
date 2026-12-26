// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.ObjectComponentControllerBase`2
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public abstract class ObjectComponentControllerBase<T, TObject> : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.IObjectComponentController where T : global::Assets.Core.Models.Users.ObjectComponents.IObjectComponentDescription where TObject : global::Assets.Core.Models.Users.LocationObject.ILocationObject
    {
        protected readonly global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer _locationObjectContainer;
        protected readonly TObject _locationObject;
        protected readonly T ComponentDescription;
        protected readonly global::Assets.Core.Models.Users.LocationObject.BattleContext _context;
        private bool _inited;

        // PORTED_RVA: 0x7616f44
        protected ObjectComponentControllerBase(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, TObject locationObject, T componentDescription)
        {
            _context = context;
            _locationObjectContainer = container;
            _locationObject = locationObject;
            ComponentDescription = componentDescription;
        }

        protected abstract void OnInit();

        protected abstract void OnDispose();

        // PORTED_RVA: 0x7616fb8
        public void Init()
        {
            if (!_inited)
            {
                _inited = true;
                OnInit();
            }
        }

        // PORTED_RVA: 0x7616fd8
        public void Dispose()
        {
            if (_inited)
            {
                _inited = false;
                OnDispose();
            }
        }
    }
}
