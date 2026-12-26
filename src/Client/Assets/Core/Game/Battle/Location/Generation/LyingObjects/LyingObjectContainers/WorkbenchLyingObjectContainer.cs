// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.WorkbenchLyingObjectContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class WorkbenchLyingObjectContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IWorkbenchComponentContainer
    {
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Builder.WorkbenchEmissionBehaviour[] _emissions;

        // PORTED_RVA: 0x4af23fc
        public override void Init(global::Assets.Core.Manager.IViewContext viewContext)
        {
            ViewContext = viewContext;
            for (int i = 0; i < _emissions.Length; i++)
            {
                if (_emissions[i])
                {
                    _emissions[i].Init(viewContext.DayNightTimeManager);
                }
            }
        }

        // PORTED_RVA: 0x4af2564
        public void SetWorkbenchWorking(bool working)
        {
            for (int i = 0; i < _emissions.Length; i++)
            {
                if (_emissions[i])
                {
                    _emissions[i].SetWorking(working);
                }
            }
        }

        // PORTED_RVA: 0x4af263c
        public override void Dispose()
        {
            for (int i = 0; i < _emissions.Length; i++)
            {
                if (_emissions[i])
                {
                    _emissions[i].Dispose();
                }
            }
        }

        // PORTED_RVA: 0x4af2704
        public WorkbenchLyingObjectContainer()
        {
        }
    }
}
