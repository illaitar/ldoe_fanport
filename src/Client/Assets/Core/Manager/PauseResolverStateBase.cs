namespace Assets.Core.Manager
{
    public abstract class PauseResolverStateBase
    {
        protected readonly GameManager _manager;
        protected readonly int _pauseTimeSeconds;

        protected bool CanResolvePause => _manager.LoadCompleted && !_manager.IsSyncSceneLoaded;

        protected PauseResolverStateBase(int pauseTimeSeconds, GameManager manager)
        {
            _manager = manager;
            _pauseTimeSeconds = pauseTimeSeconds;
        }

        public abstract void Resolve(double pauseTsDiff);
    }
}
