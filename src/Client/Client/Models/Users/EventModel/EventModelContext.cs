// PORTED_CLASS: Client.Models.Users.EventModel.EventModelContext
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.BoolFlags;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Models.Model.GlobalTimers;

namespace Client.Models.Users.EventModel
{
    public sealed class EventModelContext
    {
        public readonly Player Player;

        // PORTED_RVA: 0x4a21244
        public EventModelRuleDescription Rule { get; }

        // PORTED_RVA: 0x4a2124c
        public IAvailabilityObserver AvailabilityObserver { get; }

        // PORTED_RVA: 0x4a1ff04
        public EventModelContext(Player player, EventModelRuleDescription rule, IAvailabilityObserver availabilityRequirementObserver)
        {
            Player = player;
            Rule = rule;
            AvailabilityObserver = availabilityRequirementObserver;
        }

        // PORTED_RVA: 0x4a21254
        public bool TryGetAvailabilityGlobalTimer(out IGlobalTimer globalTimer)
        {
            globalTimer = null;
            if (Rule.AvailabilityProvider.GlobalTimer == null)
            {
                return false;
            }
            string globalTimerId = Rule.AvailabilityProvider.GetGlobalTimerId(Rule.Id);
            globalTimer = Player.Context.GlobalTimersModelView.GlobalTimers[globalTimerId];
            return globalTimer != null;
        }

        // PORTED_RVA: 0x4a21448
        public bool CheckGlobalTimerAvailability()
        {
            if (TryGetAvailabilityGlobalTimer(out IGlobalTimer globalTimer))
            {
                return globalTimer.GetActivityInfo().Item1;
            }
            return true;
        }

        // PORTED_RVA: 0x4a21510
        public bool TryGetTutorCompletionRequired(out (IQuestInfo, (BoolFlag, string)) result)
        {
            result = default;
            if (!Rule.AvailabilityProvider.TutorCompletionRequired)
            {
                return false;
            }
            IQuestInfo questInfo = Player.QuestsCollection.GetQuestInfo(Rule.AvailabilityProvider.TutorQuest);
            string tutorBoolFlag = Rule.AvailabilityProvider.TutorBoolFlag;
            result = (questInfo, (Player.BoolFlags[tutorBoolFlag], tutorBoolFlag));
            return true;
        }

        // PORTED_RVA: 0x4a21798
        public bool CheckTutorCompletion()
        {
            if (!TryGetTutorCompletionRequired(out (IQuestInfo, (BoolFlag, string)) result))
            {
                return true;
            }
            return result.Item1.IsCompleted || result.Item2.Item1.IsActive;
        }

        // PORTED_RVA: 0x4a21880
        public bool TryGetCustomCompletionQuest(out (IQuestInfo, (string, bool)) result)
        {
            result = default;
            string customCompletionQuest = Rule.AvailabilityProvider.CustomCompletionQuest;
            if (string.IsNullOrEmpty(customCompletionQuest))
            {
                return false;
            }
            IQuestInfo questInfo = Player.QuestsCollection.GetQuestInfo(customCompletionQuest);
            string customCompletionTask = Rule.AvailabilityProvider.CustomCompletionTask;
            (string, bool) taskInfo = string.IsNullOrEmpty(customCompletionTask)
                ? default
                : (customCompletionTask, questInfo.IsTaskCompleted(customCompletionTask));
            result = (questInfo, taskInfo);
            return true;
        }

        // PORTED_RVA: 0x4a21c68
        public bool TryGetPlayerLevelRequired(out (int, (int, string)) result)
        {
            result = default;
            int? playerLevelRequired = Rule.AvailabilityProvider.PlayerLevelRequired;
            if (!playerLevelRequired.HasValue)
            {
                return false;
            }
            string playerLevelResource = Rule.AvailabilityProvider.PlayerLevelResource;
            int level = ((ExperienceResource)Player.Resources[playerLevelResource]).CurrentLevelIndex + 1;
            result = (playerLevelRequired.Value, (level, playerLevelResource));
            return true;
        }

        // PORTED_RVA: 0x4a21fc4
        public bool CheckRequiredPlayerLevel()
        {
            return !TryGetPlayerLevelRequired(out (int, (int, string)) result) || result.Item2.Item1 >= result.Item1;
        }

        // PORTED_RVA: 0x4a21ffc
        public bool CheckCustomRequirement()
        {
            return Rule.AvailabilityProvider.CustomRequirement.Check(Player, Player.Context.Arguments);
        }
    }
}
