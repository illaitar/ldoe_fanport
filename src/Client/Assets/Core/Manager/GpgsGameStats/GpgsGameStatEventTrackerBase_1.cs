// PORTED_CLASS: Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventTrackerBase`1
namespace Assets.Core.Manager.GpgsGameStats
{
    public abstract class GpgsGameStatEventTrackerBase<TDescription> : global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatEventTracker, global::System.IDisposable where TDescription : global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatEventSourceDescription
    {
        private global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatsReporter _reporter;

        // PORTED_RVA: 0x6c0b3c0
        // PORTED_RVA: 0x6c0b3c8
        protected global::Assets.Core.Manager.GameManager Manager { get; private set; }

        // PORTED_RVA: 0x6c0b3d0
        protected global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventDescription Event { get; }

        // PORTED_RVA: 0x6c0b3d8
        protected TDescription Description { get; }

        // PORTED_RVA: 0x6c0b3e0
        protected GpgsGameStatEventTrackerBase(global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventDescription gameStatEvent, TDescription description)
        {
            Event = gameStatEvent;
            Description = description;
        }

        // PORTED_RVA: 0x6c0b424
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatsReporter reporter)
        {
            Manager = manager;
            _reporter = reporter;
            OnInit();
        }

        // PORTED_RVA: 0x6c0b464
        public void Dispose()
        {
            OnDispose();
            Manager = null;
            _reporter = null;
        }

        // PORTED_RVA: 0x6c0b49c
        protected virtual void OnInit()
        {
        }

        // PORTED_RVA: 0x6c0b4a0
        protected virtual void OnDispose()
        {
        }

        // PORTED_RVA: 0x6c0b4a4
        protected global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventBuilder NewEvent()
        {
            return new global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventBuilder(Event.Id, Description.Properties);
        }

        // PORTED_RVA: 0x6c0b590
        protected void Report(global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventBuilder builder)
        {
            if (_reporter != null)
            {
                _reporter.Report(builder.Build());
            }
        }
    }
}
