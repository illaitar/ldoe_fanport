namespace Assets.Core.Manager
{
    public class PauseResolverNonRestartingSceneState : PauseResolverStateBase
    {
        public PauseResolverNonRestartingSceneState(int pauseTimeSeconds, GameManager manager)
            : base(pauseTimeSeconds, manager)
        {
        }

        public override void Resolve(double pauseTsDiff)
        {
        }
    }
}
