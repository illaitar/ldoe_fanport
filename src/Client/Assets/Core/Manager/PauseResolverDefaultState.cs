namespace Assets.Core.Manager
{
    public class PauseResolverDefaultState : PauseResolverStateBase
    {
        public PauseResolverDefaultState(int pauseTimeSeconds, GameManager manager)
            : base(pauseTimeSeconds, manager)
        {
        }

        public override void Resolve(double pauseTsDiff)
        {
            if ((pauseTsDiff < 0.0 || pauseTsDiff > _pauseTimeSeconds) && CanResolvePause)
            {
                _manager.ModelView.SystemEventsModelView.PauseRestartScene();
                _manager.RestartScene();
            }
        }
    }
}
