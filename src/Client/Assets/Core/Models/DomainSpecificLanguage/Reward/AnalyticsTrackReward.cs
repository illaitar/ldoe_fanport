// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.AnalyticsTrackReward
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class AnalyticsTrackReward : Reward
    {
        private readonly ILabel _category;
        private readonly ILabel _sublabel;
        private readonly ILabel _sublabel2;
        private readonly ILabel _sublabel3;
        private readonly ILabel _action;
        private readonly ILabel _label;
        private readonly IAmount _valueAmount;
        private readonly bool _sendToDb;
        private readonly bool _sendToDevToDev;
        private readonly Dictionary<string, ILabel> _additionalParams;

        // PORTED_RVA: 0x46d3c84
        // PORTED_RVA: 0x46d43e8
        // PORTED_RVA: 0x46d52dc
        // PORTED_RVA: 0x46d5354
        public AnalyticsTrackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _category = BuildTyped<ILabel>(descrNode.GetValue("category", ""));
            _action = BuildTyped<ILabel>(descrNode.GetValue("action", ""));
            _label = BuildTyped<ILabel>(descrNode.GetValue("label", ""));
            _sublabel = BuildTyped<ILabel>(descrNode.GetValue("sublabel", ""));
            _sublabel2 = BuildTyped<ILabel>(descrNode.GetValue("sublabel_2", ""));
            _sublabel3 = BuildTyped<ILabel>(descrNode.GetValue("sublabel_3", ""));
            _valueAmount = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("value_amount", 0));
            _sendToDb = descrNode.GetBool("send_to_db", true);
            _sendToDevToDev = descrNode.GetBool("send_to_dev_to_dev", true);
            IDictionary<string, object> rawAdditionalParams = descrNode.TryGetNode("additional_params");
            if (!Equals(rawAdditionalParams, EmptyRaw.Default))
            {
                _additionalParams = rawAdditionalParams.ToDictionary(item => item.Key, item => FactoryManager.Factory.Build<ILabel>(rawAdditionalParams.GetValue<object>(item.Key)));
            }
        }

        // PORTED_RVA: 0x46d43f0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            string category = arguments != null && arguments.ContainsKey("category")
                ? arguments.GetString("category", "")
                : _category.GetLabel(entity, arguments);
            string action = arguments != null && arguments.ContainsKey("action")
                ? arguments.GetString("action", "")
                : _action.GetLabel(entity, arguments);
            string label = arguments != null && arguments.ContainsKey("label")
                ? arguments.GetString("label", "")
                : _label.GetLabel(entity, arguments);
            string sublabel = arguments != null && arguments.ContainsKey("sublabel")
                ? arguments.GetString("sublabel", "")
                : _sublabel.GetLabel(entity, arguments);
            string sublabel2 = arguments != null && arguments.ContainsKey("sublabel_2")
                ? arguments.GetString("sublabel_2", "")
                : _sublabel2.GetLabel(entity, arguments);
            string sublabel3 = arguments != null && arguments.ContainsKey("sublabel_3")
                ? arguments.GetString("sublabel_3", "")
                : _sublabel3.GetLabel(entity, arguments);
            int value = arguments != null && arguments.ContainsKey("value")
                ? (int)arguments.GetLong("value")
                : (int)_valueAmount.Generate(entity, arguments);

            IDictionary<string, object> additionalParams = CalculateParams(entity, arguments);
            if (!string.IsNullOrEmpty(sublabel2))
            {
                additionalParams ??= new Dictionary<string, object>();
                additionalParams["sublabel_2"] = sublabel2;
            }
            if (!string.IsNullOrEmpty(sublabel3))
            {
                additionalParams ??= new Dictionary<string, object>();
                additionalParams["sublabel_3"] = sublabel3;
            }

            entity.Context.AnalyticsManager.CustomTrack(_sendToDb, _sendToDevToDev, category, action, label, value, sublabel, additionalParams);
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x46d5098
        // PORTED_RVA: 0x46d5264
        // PORTED_RVA: 0x46d5318
        // PORTED_RVA: 0x46d5488
        private IDictionary<string, object> CalculateParams(IEntity entity, IArguments arguments)
        {
            if (_additionalParams == null)
            {
                return null;
            }
            return _additionalParams.ToDictionary(item => item.Key, item => (object)item.Value.GetLabel(entity, arguments));
        }
    }
}
