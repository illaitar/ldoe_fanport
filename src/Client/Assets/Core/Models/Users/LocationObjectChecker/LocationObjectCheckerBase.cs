// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.LocationObjectCheckerBase
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Core.Models.Typed;
using Extensions;
using I2.Loc;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public abstract class LocationObjectCheckerBase : TypedDescription, ILocationObjectChecker, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly string _notificationType;
        protected readonly string Notification;
        private readonly IDictionary<string, object> _notificationArgs;

        // PORTED_RVA: 0x604ebd4
        protected LocationObjectCheckerBase(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _notificationType = descrNode.GetString("notification_type", "simple");
            _notificationArgs = RawNodeDetacher.DetachRawNode(descrNode.TryGetNode("notification_args"));
            Notification = descrNode.GetString("notification", "");
        }

        // PORTED_RVA: 0x605c380
        public virtual bool Check(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            bool result = OnCheck(context, owner, target, reasoner);
            if (!result && !string.IsNullOrEmpty(Notification))
            {
                AddNotification(context, owner, target, reasoner, Notification);
            }
            return result;
        }

        // PORTED_RVA: 0x605c3f8
        private void AddNotification(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner, string notification)
        {
            if (_notificationType == "simple")
            {
                AddNotificationToReasoner(context, owner, target, reasoner, notification);
            }
            else if (_notificationType == "typed")
            {
                AddTypedNotificationToReasoner(context, owner, target, reasoner, notification);
            }
            else
            {
                AddSpeechNotificationToReasoner(context, owner, target, reasoner, notification);
            }
        }

        // PORTED_RVA: 0x605c4f0
        private void AddTypedNotificationToReasoner(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner, string notification)
        {
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddString("main_term", notification);
            foreach (KeyValuePair<string, object> arg in _notificationArgs)
            {
                arguments.Set(arg.Key, arg.Value);
            }
            reasoner.AddReason(1000, _notificationArgs.GetString("type", ""), arguments);
        }

        // PORTED_RVA: 0x605cb2c
        protected virtual void AddNotificationToReasoner(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner, string speech)
        {
            AddSimpleNotificationToReasoner(reasoner, LocalizationManager.GetTermTranslation(speech, true, 0, true, false, null, null, true), 100, "bad");
        }

        // PORTED_RVA: 0x605c91c
        protected void AddSpeechNotificationToReasoner(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner, string speech)
        {
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddString("speech", LocalizationManager.GetTermTranslation(speech, true, 0, true, false, null, null, true));
            arguments.AddString("type", "neutral");
            arguments.AddLong("duration", 3L);
            arguments.AddObject("speaker", owner);
            reasoner.AddReason(1000, "simple_speech", arguments);
        }

        protected abstract bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner);

        // PORTED_RVA: 0x605ab6c
        protected void AddSimpleNotificationToReasoner(IReasoner reasoner, string message, int priority = 100, string notificationType = "bad")
        {
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddString("message", message);
            arguments.AddString("type", notificationType);
            reasoner.AddReason(priority, "simple_notify", arguments);
        }
    }
}
