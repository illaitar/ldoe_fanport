// PORTED_CLASS: Assets.Core.Manager.GpgsAchievements.GpgsAchievementProgressTrackerBase`1
using System;

namespace Assets.Core.Manager.GpgsAchievements
{
    internal abstract class GpgsAchievementProgressTrackerBase<TDescription> : IGpgsAchievementProgressTracker, IDisposable
        where TDescription : IGpgsAchievementProgressDescription
    {
        // PORTED_RVA: 0x6c0ac58
        // PORTED_RVA: 0x6c0ac60
        protected GameManager Manager { get; private set; }

        // PORTED_RVA: 0x6c0ac68
        protected GpgsAchievementDescription Achievement { get; }

        // PORTED_RVA: 0x6c0ac70
        protected TDescription Description { get; }

        // PORTED_RVA: 0x6c0ac78
        public bool IsRetroactive => Description.Retroactive;

        // PORTED_RVA: 0x6c0ad18
        protected GpgsAchievementProgressTrackerBase(GpgsAchievementDescription achievement, TDescription description)
        {
            Achievement = achievement;
            Description = description;
        }

        // PORTED_RVA: 0x6c0ad5c
        public void Init(GameManager manager)
        {
            Manager = manager;
            OnInit();
            if (IsRetroactive && Manager != null && Manager.GpgsAchievementsManager != null)
            {
                OnRefresh();
            }
        }

        // PORTED_RVA: 0x6c0adc8
        public void Refresh()
        {
            if (Manager == null || Manager.GpgsAchievementsManager == null)
            {
                return;
            }
            OnRefresh();
        }

        // PORTED_RVA: 0x6c0ade8
        public void Dispose()
        {
            OnDispose();
            Manager = null;
        }

        // PORTED_RVA: 0x6c0ae10
        protected virtual void OnInit()
        {
        }

        // PORTED_RVA: 0x6c0ae14
        protected virtual void OnRefresh()
        {
        }

        // PORTED_RVA: 0x6c0ae18
        protected virtual void OnDispose()
        {
        }

        // PORTED_RVA: 0x6c0ae1c
        protected bool AddProgress(int amount)
        {
            if (Manager == null || Manager.GpgsAchievementsManager == null)
            {
                return false;
            }
            return Manager.GpgsAchievementsManager.AddProgress(Achievement, amount);
        }

        // PORTED_RVA: 0x6c0ae48
        protected bool SetProgressAtLeast(int progress)
        {
            if (Manager == null || Manager.GpgsAchievementsManager == null)
            {
                return false;
            }
            return Manager.GpgsAchievementsManager.SetProgressAtLeast(Achievement, progress);
        }
    }
}
