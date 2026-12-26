// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ShowFollowNotifyReward
using System.Collections.Generic;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ShowFollowNotifyReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly string _notifyTerm;
        private readonly string _notifyIcon;
        private readonly List<ILabel> _notifyParameters;
        private readonly string _notifySound;
        private readonly Color _notifyColor;
        private readonly Color _iconColor;
        private readonly string _notifyType;
        private readonly string _notifyAlign;

        // PORTED_RVA: 0x472a41c
        public ShowFollowNotifyReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _notifyType = descrNode.GetString("notify_type", "neutral");
            _notifyTerm = descrNode.GetString("notify_term", string.Empty);
            _notifySound = descrNode.GetString("notify_sound", string.Empty);
            _notifyIcon = descrNode.GetString("notify_icon", string.Empty);
            _notifyColor = descrNode.ContainsKey("notify_color") ? descrNode.GetColor("notify_color") : default;
            _iconColor = descrNode.GetColor("icon_color", Color.white);
            _notifyAlign = descrNode.GetString("notify_align", string.Empty);
            if (descrNode.ContainsKey("notify_parameters"))
            {
                IList<object> parameters = descrNode.GetArray("notify_parameters");
                _notifyParameters = new List<ILabel>(parameters.Count);
                foreach (object param in parameters)
                {
                    _notifyParameters.Add(BuildTyped<ILabel>(param));
                }
            }
        }

        // PORTED_RVA: 0x472ab90
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            Notify notify = new Notify
            {
                Text = GetMessageWithParameters(entity, arguments),
                HudType = GetHudNotifyType(_notifyType),
                Icon = _notifyIcon,
                TextColor = _notifyColor,
                IconColor = _iconColor,
                IsAlignCenter = _notifyAlign == "center"
            };
            entity.Context.Player.ShowNotificationMessage(notify, _notifySound);
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x472af98
        private NotifyHudType GetHudNotifyType(string type)
        {
            if (type == "good")
            {
                return NotifyHudType.Good;
            }

            if (type == "neutral")
            {
                return NotifyHudType.Neutral;
            }

            return NotifyHudType.Bad;
        }

        // PORTED_RVA: 0x472ad5c
        private string GetMessageWithParameters(IEntity entity, IArguments arguments)
        {
            string translation = LocalizationManager.GetTermTranslation(_notifyTerm);
            if (_notifyParameters == null || _notifyParameters.Count < 1)
            {
                return translation;
            }

            object[] args = new object[_notifyParameters.Count];
            for (int i = 0; i < _notifyParameters.Count; i++)
            {
                args[i] = _notifyParameters[i].GetLabel(entity, arguments);
            }

            return string.Format(translation, args);
        }
    }
}
