using Assets.Core.Game.Battle;
using Assets.Core.Models.Entity;

namespace Assets.Core.Manager
{
    public class ViewContext : IViewContext
    {
        public IEntityContext EntityContext { get; }
        public ISoundManager SoundManager { get; }
        public IObjectsCacheManager CacheManager { get; }
        public IDayNightTimeManager DayNightTimeManager { get; }
        public IUiController UiController => SceneController.UiController;
        public IMainSceneController SceneController => GameSceneManager.CurrentScene.SceneController;
        public GameSceneManager GameSceneManager { get; }

        public ViewContext(IEntityContext entityContext, ISoundManager soundManager, IObjectsCacheManager cacheManager, IDayNightTimeManager dayNightTimeManager, GameSceneManager gameSceneManager)
        {
            EntityContext = entityContext;
            SoundManager = soundManager;
            CacheManager = cacheManager;
            DayNightTimeManager = dayNightTimeManager;
            GameSceneManager = gameSceneManager;
        }
    }
}
