// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.RewardTaskDescription
using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [ProducerType(typeof(IProducerTaskDescription), "reward")]
    public class RewardTaskDescription : ProducerTaskDescription
    {
        // PORTED_RVA: 0x4617e40
        [FieldLabel(null)]
        public RewardTarget Target { get; }

        // PORTED_RVA: 0x4617e48
        [FieldLabel("Tracking Key")]
        [ShowWhen("Target", new object[] { "tracked" })]
        [TrackingKey]
        public ProducerInput<string> TrackingKey { get; }

        // PORTED_RVA: 0x4617e54
        [FieldExclude]
        public IList<object> RewardsRaw { get; }

        // PORTED_RVA: 0x4617e5c
        public IList<IReward> Rewards { get; }

        // PORTED_RVA: 0x4617e64
        public RewardTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Target = ParseEnumField(descrNode, "target", "player", RewardTarget.Player);
            TrackingKey = StringInput(descrNode, "tracking_key", string.Empty);
            RewardsRaw = descrNode.GetObjectList("rewards");
            Rewards = BuildRewards(RewardsRaw, AddParseDiagnostic);
        }

        // PORTED_RVA: 0x4618030
        public static IList<IReward> BuildRewards(object rewardsRaw, Action<string, string> reportDiagnostic = null)
        {
            List<IReward> list = new List<IReward>();
            if (!(rewardsRaw is IEnumerable enumerable) || rewardsRaw is string)
            {
                return list;
            }

            int index = 0;
            foreach (object item in enumerable)
            {
                if (!(item is IDictionary<string, object> dict))
                {
                    reportDiagnostic?.Invoke(string.Format("rewards[{0}]", index), "Запись награды должна быть объектом");
                }
                else
                {
                    string type = dict.GetString("type", string.Empty);
                    if (string.IsNullOrWhiteSpace(type))
                    {
                        reportDiagnostic?.Invoke(string.Format("rewards[{0}].type", index), "У награды обязателен тип");
                    }
                    else
                    {
                        try
                        {
                            IReward reward = FactoryManager.Factory.Build<IReward>(type, new object[] { dict });
                            if (reward == null)
                            {
                                reportDiagnostic?.Invoke(string.Format("rewards[{0}]", index), "Неизвестный тип награды '" + type + "'");
                            }
                            else
                            {
                                list.Add(reward);
                            }
                        }
                        catch (Exception ex)
                        {
                            reportDiagnostic?.Invoke(string.Format("rewards[{0}]", index), "Не удалось собрать награду '" + type + "': " + ex.Message);
                        }
                    }
                }

                index++;
            }

            return list;
        }

        // PORTED_RVA: 0x461880c
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (Target == RewardTarget.Tracked)
            {
                ProducerTrackingKeys.ValidateRead(context, "tracking_key", TrackingKey.FallbackValue, true);
                if (string.IsNullOrWhiteSpace(TrackingKey.FallbackValue) && !context.HasRootInputBinding("tracking_key"))
                {
                    context.ErrorAt("reward-tracking-key", "tracking_key", "Reward по отслеживаемым сущностям нужен Tracking Key");
                }
            }
        }
    }
}
