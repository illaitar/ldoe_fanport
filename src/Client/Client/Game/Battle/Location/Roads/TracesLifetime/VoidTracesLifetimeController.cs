using Assets.Core.Any;
using Common.ReactCore;

namespace Client.Game.Battle.Location.Roads.TracesLifetime
{
    public class VoidTracesLifetimeController : BaseCoreController, ITracesLifetimeController, IController
    {
        public static ITracesLifetimeController Instance { get; } = new VoidTracesLifetimeController();

        protected override void OnActivate()
        {
        }

        public void AddTrace(TracePoint trace)
        {
        }

        public void Update(double deltaTime)
        {
        }

        public void RemoveAll()
        {
        }

        protected override void OnDeactivate()
        {
        }

        public VoidTracesLifetimeController()
        {
        }
    }
}
