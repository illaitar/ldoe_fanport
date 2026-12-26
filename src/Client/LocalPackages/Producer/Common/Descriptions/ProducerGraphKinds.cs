// PORTED_CLASS: LocalPackages.Producer.Common.Descriptions.ProducerGraphKinds
namespace LocalPackages.Producer.Common.Descriptions
{
    public static class ProducerGraphKinds
    {
        public const string ProducerKey = "producer";
        public const string QuestKey = "quest";
        public const string BehaviorKey = "behavior";

        // PORTED_RVA: 0x44ceca0
        public static ProducerGraphKind Of(IProducerDescription description)
        {
            return description is IProducerGraphKindDescription kindDescription ? kindDescription.Kind : ProducerGraphKind.Producer;
        }

        // PORTED_RVA: 0x44ced54
        public static bool IsQuest(IProducerDescription description)
        {
            return Of(description) == ProducerGraphKind.Quest;
        }

        // PORTED_RVA: 0x44ced6c
        public static bool IsBehavior(IProducerDescription description)
        {
            return Of(description) == ProducerGraphKind.Behavior;
        }

        // PORTED_RVA: 0x44ced84
        public static string ToKey(ProducerGraphKind kind)
        {
            if (kind == ProducerGraphKind.Quest)
            {
                return QuestKey;
            }

            if (kind == ProducerGraphKind.Behavior)
            {
                return BehaviorKey;
            }

            return ProducerKey;
        }

        // PORTED_RVA: 0x44cee08
        public static string Icon(ProducerGraphKind kind)
        {
            if (kind == ProducerGraphKind.Quest)
            {
                return "★";
            }

            if (kind == ProducerGraphKind.Behavior)
            {
                return "◉";
            }

            return "⚙";
        }

        // PORTED_RVA: 0x44cee8c
        public static string ChipLabel(ProducerGraphKind kind)
        {
            string suffix;
            if (kind == ProducerGraphKind.Quest)
            {
                suffix = " квест";
            }
            else if (kind == ProducerGraphKind.Behavior)
            {
                suffix = " поведение";
            }
            else
            {
                suffix = " продюсер";
            }

            return Icon(kind) + suffix;
        }

        // PORTED_RVA: 0x44cef1c
        public static bool TryParseKey(string key, out ProducerGraphKind kind)
        {
            if (string.IsNullOrEmpty(key) || key == ProducerKey)
            {
                kind = ProducerGraphKind.Producer;
                return true;
            }

            if (key == QuestKey)
            {
                kind = ProducerGraphKind.Quest;
                return true;
            }

            if (key == BehaviorKey)
            {
                kind = ProducerGraphKind.Behavior;
                return true;
            }

            kind = ProducerGraphKind.Producer;
            return false;
        }
    }
}
