using Assets.Core.Any;
using Common.ReactCore;

namespace Assets.Core.Manager.ConnectionInitializers
{
    public abstract class ConnectionInitializer : BaseCoreController, IConnectionInitializer, IController
    {
        protected readonly GameManager _manager;
        public event ConnectionInitializedHandler OnInitialized;
        public bool WasSystemRequirementDialogOpened { get; set; }

        protected ConnectionInitializer(GameManager manager)
        {
            _manager = manager;
        }

        protected void CallInitialized(ConnectionInfo connectionInfo, int attemptsCount)
        {
            OnInitialized?.Invoke(connectionInfo, attemptsCount);
        }
    }
}
