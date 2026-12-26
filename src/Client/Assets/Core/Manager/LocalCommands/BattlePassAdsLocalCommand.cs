// PORTED_CLASS: Assets.Core.Manager.LocalCommands.BattlePassAdsLocalCommand
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;
using Assets.Core.Game.Dialogs.Seasons.BattlePass;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Manager.LocalCommands
{
    public class BattlePassAdsLocalCommand : ActionLocalCommand
    {
        private const string AdsWatchedCountKey = "bp_ads_watched_count";
        private const string AdsWatchedLastResetTsKey = "bp_ads_watched_last_reset_ts";
        private const string DailyResetTimerId = "single_daily_reset_timer";
        private const string ExperienceAmountKey = "experience_amount";
        private readonly long _seasonEndTs;
        private readonly long _experienceAmount;

        // PORTED_RVA: 0x585ae7c
        public override string Type => "battle_pass_ads_local_command";

        // PORTED_RVA: 0x585aebc
        public BattlePassAdsLocalCommand(GameManager manager, IDictionary<string, object> initNode) : base(manager, initNode)
        {
            _seasonEndTs = initNode.GetLong("season_end_ts", 0L);
            _experienceAmount = initNode.GetLong("experience_amount", 0L);
        }

        // PORTED_RVA: 0x585af68
        public BattlePassAdsLocalCommand(IEntity entity, string actionDescriptionId, long seasonEndTs, long experienceAmount) : base(entity, actionDescriptionId)
        {
            _seasonEndTs = seasonEndTs;
            _experienceAmount = experienceAmount;
        }

        // PORTED_RVA: 0x585afac
        public override void Execute()
        {
            if (!(Entity.Context.TsNow.Now > _seasonEndTs))
            {
                base.Execute();
            }
        }

        // PORTED_RVA: 0x585b0e8
        protected override (IEntity, IArguments) GetParamsForActionReward()
        {
            Arguments arguments = new Arguments();
            arguments.AddLong("experience_amount", _experienceAmount);
            return (Entity, arguments);
        }

        // PORTED_RVA: 0x585b1a4
        protected override void OnExecute()
        {
            PlayerStorageModel battlePassStorageModel = BattlePassHelper.PlayerStorage.GetBattlePassStorageModel(Entity.Context.Player);
            int num = battlePassStorageModel.PropertiesNode.GetInt("bp_ads_watched_count", 0);
            long num2 = battlePassStorageModel.PropertiesNode.GetLong("bp_ads_watched_last_reset_ts", 0L);
            long num3 = (long)Entity.Context.TsNow.Now;
            if (num2 <= 0)
            {
                if (num > 0)
                {
                    num = 0;
                }
                num2 = num3;
            }
            else if (Entity.Context.GlobalTimersModelView.GlobalTimers["single_daily_reset_timer"].GetCompletionInfo(TimeSpan.FromSeconds(num2)).Item1)
            {
                num = 0;
                num2 = num3;
            }
            battlePassStorageModel.SetProperty("bp_ads_watched_count", num + 1);
            battlePassStorageModel.SetProperty("bp_ads_watched_last_reset_ts", num2);
        }

        // PORTED_RVA: 0x585b5f0
        protected override void OnSerialize(ISerializeWriter writer)
        {
            base.OnSerialize(writer);
            writer.NextValue();
            writer.WriteKeyValue("season_end_ts", _seasonEndTs);
            writer.NextValue();
            writer.WriteKeyValue("experience_amount", _experienceAmount);
        }
    }
}
