// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.DailyLoginModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin
{
    public class DailyLoginModel : global::Assets.Core.Any.BaseCoreController, global::Assets.Core.Models.Model.IModel, global::Assets.Core.Models.SerializableModels.ISerializableObject
    {
        private readonly global::Assets.Core.Models.Entity.EntityContext _context;
        private readonly global::Models.Model.GlobalTimers.IGlobalTimer _globalTimer;
        private double _lastCheckedDayTs;
        private int _adsLastIntervalUsed;
        private int _showedDaysCount;
        private global::Assets.Core.Models.DailyLogin.IDailyLoginRewardsSetList _defaultRewardsSetList = new global::Assets.Core.Models.DailyLogin.EmptyDailyLoginRewardsSetList();
        private bool _wasDialogTriedToAutoOpen;

        // PORTED_RVA: 0x4f9b774
        // PORTED_RVA: 0x4f9b824
        public event global::System.Action<global::Assets.Core.Models.DailyLogin.DailyLoginDialogItemDescription> RewardClaimed;
        // PORTED_RVA: 0x4f988c8
        // PORTED_RVA: 0x4f9a814
        public event global::System.Action CheckedDaysIncreased;
        // PORTED_RVA: 0x4f9882c
        // PORTED_RVA: 0x4f9a778
        public event global::System.Action CurrentSetListUpdated;
        // PORTED_RVA: 0x4f98964
        // PORTED_RVA: 0x4f9a8b0
        public event global::System.Action PeriodChanged;

        // PORTED_RVA: 0x4f9b8d4
        public global::Assets.Core.Models.DailyLogin.DailyLoginDescription ViewDescription { get; }
        // PORTED_RVA: 0x4f9b8dc
        // PORTED_RVA: 0x4f9b8e4
        public global::Assets.Core.Models.DailyLogin.IDailyLoginRewardsSetList CurrentSetList { get; private set; }
        // PORTED_RVA: 0x4f9b8ec
        // PORTED_RVA: 0x4f9b8f4
        public long CurrentPeriodStartTs { get; private set; }
        // PORTED_RVA: 0x4f9b8fc
        // PORTED_RVA: 0x4f9b904
        public long CurrentPeriodEndTs { get; private set; }
        // PORTED_RVA: 0x4f9b90c
        // PORTED_RVA: 0x4f9b914
        public int CheckedDaysCount { get; private set; }
        // PORTED_RVA: 0x4f9b91c
        // PORTED_RVA: 0x4f9b924
        public int ClaimedRewardsCount { get; private set; }

        public bool IsSerializable
        {
            // PORTED_RVA: 0x4f9b92c
            get => true;
        }

        private bool NeedToShowDialogOnLogin
        {
            // PORTED_RVA: 0x4f9b934
            get => !(CurrentSetList is global::Assets.Core.Models.DailyLogin.EmptyDailyLoginRewardsSetList) &&
                   !_wasDialogTriedToAutoOpen &&
                   _showedDaysCount > 0 &&
                   CheckedDaysCount > _showedDaysCount &&
                   ClaimedRewardsCount < CurrentSetList.AllRewardsCount;
        }

        private bool NeedToShowDialogOnGlobalMap
        {
            // PORTED_RVA: 0x4f9ba54
            get => !(CurrentSetList is global::Assets.Core.Models.DailyLogin.EmptyDailyLoginRewardsSetList) &&
                   _showedDaysCount == 0;
        }

        // PORTED_RVA: 0x4f9badc
        public DailyLoginModel(global::Assets.Core.Models.Entity.EntityContext context, global::System.Collections.Generic.IDictionary<string, object> initNode)
        {
            _context = context;
            ViewDescription = _context.References.DailyLogin;
            _globalTimer = _context.GlobalTimersModelView.GlobalTimers[ViewDescription.GlobalTimerId];
            _lastCheckedDayTs = global::Extensions.RawNodeExtension.GetLong(initNode, "last_checked_day_ts", 0);
            _showedDaysCount = global::Extensions.RawNodeExtension.GetInt(initNode, "showed_days_count", 0);
            _adsLastIntervalUsed = global::Extensions.RawNodeExtension.GetInt(initNode, "ads_last_interval_used", 0);
            CheckedDaysCount = global::Extensions.RawNodeExtension.GetInt(initNode, "checked_days_count", 0);
            ClaimedRewardsCount = global::Extensions.RawNodeExtension.GetInt(initNode, "claimed_days_count", 0);
            CurrentPeriodStartTs = global::Extensions.RawNodeExtension.GetLong(initNode, "current_period_start_ts", 0);
            CurrentPeriodEndTs = global::Extensions.RawNodeExtension.GetLong(initNode, "current_period_end_ts", 0);
            string setId = global::Extensions.RawNodeExtension.GetString(initNode, "current_set_id", string.Empty);
            if (_context.TsNow.Now <= CurrentPeriodEndTs && ViewDescription.RewardsSetList.TryGetValue(setId, out global::Assets.Core.Models.DailyLogin.DailyLoginRewardsSetList setList))
            {
                CurrentSetList = setList;
            }
            else
            {
                UpdateCurrentSetList();
            }
            if (TryToUpdateLastCheckedTs())
            {
                CheckedDaysCount++;
                CheckedDaysIncreased?.Invoke();
            }
        }

        // PORTED_RVA: 0x4f9c40c
        public void TryToAutoOpenDialog()
        {
            if (CheckNeedOpenDialog())
            {
                _context.ModelView.DialogsModel.ShowOverlayDialogDeferred(
                    new global::Assets.Core.Manager.ModelViews.DialogParams("daily_login", null));
            }
            _wasDialogTriedToAutoOpen = true;
        }

        // PORTED_RVA: 0x4f9c4ec
        private bool CheckNeedOpenDialog()
        {
            if (_context.Player.GlobalMapMovement.IsInsideLocation)
            {
                return NeedToShowDialogOnLogin;
            }
            if (!NeedToShowDialogOnGlobalMap)
            {
                return false;
            }
            return ViewDescription.AdditionalGlobalMapAutoShowDialogRequirement.Check(_context.Player, _context.Arguments);
        }

        // PORTED_RVA: 0x4f9bef0
        private void UpdateCurrentSetList()
        {
            CurrentSetList = GetCurrentSetList();
            CurrentPeriodStartTs = (long)CurrentSetList.StartTs.Generate(_context.Player, _context.Arguments);
            long endTsSeconds = (long)CurrentSetList.EndTs.Generate(_context.Player, _context.Arguments);
            global::System.TimeSpan endSpan = _globalTimer.GetEndOfPeriodByRelativeTs(global::System.TimeSpan.FromSeconds(endTsSeconds));
            endSpan = endSpan.Add(global::System.TimeSpan.FromSeconds(-1.0));
            CheckedDaysCount = 0;
            ClaimedRewardsCount = 0;
            _adsLastIntervalUsed = 0;
            _showedDaysCount = 0;
            CurrentPeriodEndTs = (long)endSpan.TotalSeconds;
            CurrentSetListUpdated?.Invoke();
        }

        // PORTED_RVA: 0x4f9c8b0
        protected override void OnActivate()
        {
            _context.GlobalTimersModelView.AddCompletionCallback(_context.References.DailyLogin.GlobalTimerId, OnGlobalTimerComplete);
        }

        // PORTED_RVA: 0x4f9c960
        protected override void OnDeactivate()
        {
            _context.GlobalTimersModelView.RemoveCompletionCallback(_context.References.DailyLogin.GlobalTimerId, OnGlobalTimerComplete);
        }

        // PORTED_RVA: 0x4f9ca10
        private void OnGlobalTimerComplete()
        {
            if (_context.TsNow.Now > CurrentPeriodEndTs)
            {
                UpdateCurrentSetList();
            }
            PeriodChanged?.Invoke();
        }

        // PORTED_RVA: 0x4f9c618
        private global::Assets.Core.Models.DailyLogin.IDailyLoginRewardsSetList GetCurrentSetList()
        {
            foreach (string key in ViewDescription.RewardsSetList.Keys)
            {
                global::Assets.Core.Models.DailyLogin.DailyLoginRewardsSetList setList = ViewDescription.RewardsSetList[key];
                if (setList.ActiveRequirement.Check(_context.Player, _context.Arguments))
                {
                    return setList;
                }
            }
            return _defaultRewardsSetList;
        }

        // PORTED_RVA: 0x4f9a1c0
        public int GetSkippedRewardsCount()
        {
            if (CurrentSetList is global::Assets.Core.Models.DailyLogin.EmptyDailyLoginRewardsSetList)
            {
                return 0;
            }
            int currentInterval = GetCurrentIntervalNumber();
            int checkedRewardsCount = CurrentSetList.Weeks.Sum(week => week.Items.Count(item => item.DayAmount <= CheckedDaysCount));
            int count = global::System.Math.Min(CurrentSetList.AllRewardsCount, currentInterval) - checkedRewardsCount;
            return count < 1 ? 0 : count;
        }

        // PORTED_RVA: 0x4f9caf4
        public int GetCurrentIntervalNumber()
        {
            if (CurrentSetList is global::Assets.Core.Models.DailyLogin.EmptyDailyLoginRewardsSetList)
            {
                return 0;
            }
            return (int)((_context.TsNow.Now - CurrentPeriodStartTs) / _globalTimer.Duration.TotalSeconds);
        }

        // PORTED_RVA: 0x4f98fac
        public bool HaveAdsSkip()
        {
            if (CurrentSetList is global::Assets.Core.Models.DailyLogin.EmptyDailyLoginRewardsSetList)
            {
                return false;
            }
            if (CurrentSetList.SkipOnlyForAds)
            {
                return true;
            }
            return _adsLastIntervalUsed < GetCurrentIntervalNumber();
        }

        // PORTED_RVA: 0x4f9cd0c
        public void UpdateAdsTs()
        {
            _adsLastIntervalUsed = GetCurrentIntervalNumber();
        }

        // PORTED_RVA: 0x4f9cd24
        public void SetAdsTs(int adsLastIntervalUsed)
        {
            _adsLastIntervalUsed = adsLastIntervalUsed;
        }

        // PORTED_RVA: 0x4f98e54
        public void UpdateShowedDaysCount()
        {
            _showedDaysCount = CheckedDaysCount;
        }

        // PORTED_RVA: 0x4f9c3e4
        public void IncreaseCheckedDays(int amount)
        {
            CheckedDaysCount += amount;
            CheckedDaysIncreased?.Invoke();
        }

        // PORTED_RVA: 0x4f9c2d4
        private bool TryToUpdateLastCheckedTs()
        {
            if (CurrentSetList is global::Assets.Core.Models.DailyLogin.EmptyDailyLoginRewardsSetList)
            {
                return false;
            }
            if (IsCheckedToday())
            {
                return false;
            }
            _lastCheckedDayTs = _context.TsNow.Now;
            return true;
        }

        // PORTED_RVA: 0x4f9cd2c
        public bool IsCheckedToday()
        {
            double now = _context.TsNow.Now;
            double beginSeconds = _globalTimer.BeginTs.TotalSeconds;
            double durationSeconds = _globalTimer.Duration.TotalSeconds;
            long currentInterval = (long)((now - beginSeconds) / durationSeconds);
            long lastCheckedInterval = (long)((_lastCheckedDayTs - _globalTimer.BeginTs.TotalSeconds) / _globalTimer.Duration.TotalSeconds);
            return currentInterval <= lastCheckedInterval;
        }

        // PORTED_RVA: 0x4f9d05c
        private global::System.Collections.Generic.IEnumerable<global::Assets.Core.Models.DailyLogin.DailyLoginDialogItemDescription> ItemsForClaim()
        {
            foreach (global::Assets.Core.Models.DailyLogin.DailyLoginDialogWeekDescription week in CurrentSetList.Weeks)
            {
                foreach (global::Assets.Core.Models.DailyLogin.DailyLoginDialogItemDescription item in week.Items)
                {
                    if (item.IsActive(CheckedDaysCount) && !item.IsClaimed(ClaimedRewardsCount))
                    {
                        yield return item;
                    }
                }
            }
        }

        // PORTED_RVA: 0x4f9916c
        public int GetUnclaimedRewardsCount()
        {
            return ItemsForClaim().Count();
        }

        // PORTED_RVA: 0x4f993a8
        public void ClaimAllUnclaimedRewards(global::Assets.Core.Manager.GameManager manager)
        {
            foreach (global::Assets.Core.Models.DailyLogin.DailyLoginDialogItemDescription item in ItemsForClaim())
            {
                string rewardName = global::RewardInfoCalculator.GetInfo(item.Reward, manager).First().Name;
                Award(item);
                _context.AnalyticsManager.CustomTrack(true, true, "daily_login", "claim", rewardName, item.DayAmount, CurrentSetList.Id);
            }
        }

        // PORTED_RVA: 0x4f9d0d0
        private void Award(global::Assets.Core.Models.DailyLogin.DailyLoginDialogItemDescription item)
        {
            item.Reward.Award(_context.Player, _context.Arguments);
            ClaimedRewardsCount++;
            RewardClaimed?.Invoke(item);
        }

        // PORTED_RVA: 0x4f9d1f0
        public void Serialize(global::Assets.Core.Any.ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("last_checked_day_ts", _lastCheckedDayTs);
            writer.NextValue();
            writer.WriteKeyValue("showed_days_count", _showedDaysCount);
            writer.NextValue();
            writer.WriteKeyValue("ads_last_interval_used", _adsLastIntervalUsed);
            writer.NextValue();
            writer.WriteKeyValue("current_period_start_ts", CurrentPeriodStartTs);
            writer.NextValue();
            writer.WriteKeyValue("current_period_end_ts", CurrentPeriodEndTs);
            writer.NextValue();
            writer.WriteKeyValue("current_set_id", CurrentSetList.Id);
            writer.NextValue();
            writer.WriteKeyValue("checked_days_count", CheckedDaysCount);
            writer.NextValue();
            writer.WriteKeyValue("claimed_days_count", ClaimedRewardsCount);
            writer.WriteDictionaryEnd();
        }
    }
}
