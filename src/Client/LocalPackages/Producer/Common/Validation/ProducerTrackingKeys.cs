// PORTED_CLASS: LocalPackages.Producer.Common.Validation.ProducerTrackingKeys
using System;
using System.Collections.Generic;
using System.Reflection;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.Validation
{
    public static class ProducerTrackingKeys
    {
        // PORTED_RVA: 0x5f210e4
        private static readonly Dictionary<Type, IReadOnlyList<MemberInfo>> SourceMembersByType = new Dictionary<Type, IReadOnlyList<MemberInfo>>();

        // PORTED_RVA: 0x5f1ff4c
        public static bool HasOwner(ProducerGraphKind kind)
        {
            return kind != ProducerGraphKind.Quest;
        }

        // PORTED_RVA: 0x5f1ff58
        public static IReadOnlyList<MemberInfo> GetSourceMembers(Type descriptionType)
        {
            if (descriptionType == null)
            {
                return Array.Empty<MemberInfo>();
            }

            if (SourceMembersByType.TryGetValue(descriptionType, out IReadOnlyList<MemberInfo> cached))
            {
                return cached;
            }

            List<MemberInfo> members = new List<MemberInfo>();
            MemberInfo[] all = descriptionType.GetMembers(BindingFlags.Instance | BindingFlags.Public);
            for (int i = 0; i < all.Length; i++)
            {
                MemberInfo member = all[i];
                if ((member is PropertyInfo || member is FieldInfo) && member.GetCustomAttribute<TrackingKeySourceAttribute>() != null)
                {
                    members.Add(member);
                }
            }

            SourceMembersByType[descriptionType] = members;
            return members;
        }

        // PORTED_RVA: 0x5f202a8
        public static void ValidateRead(IProducerNodeValidationContext context, string jsonKey, string key, bool ownerAllowed = true)
        {
            if (string.IsNullOrWhiteSpace(key) || context.HasRootInputBinding(jsonKey))
            {
                return;
            }

            if (key == "owner")
            {
                ValidateOwnerRead(context, jsonKey, ownerAllowed);
                return;
            }

            IProducerDescription producer = context.Producer;
            if (producer == null || producer.Tasks == null)
            {
                return;
            }

            HashSet<string> sourceKeys = CollectSourceKeys(producer);
            if (!sourceKeys.Contains(key))
            {
                context.ErrorAt(
                    "tracking-key-unknown",
                    jsonKey,
                    "Ключ '" + key + "' в этом графе никто не выдаёт: ключи дают Spawn Avatar и Find");
            }
        }

        // PORTED_RVA: 0x5f20e8c
        public static void ValidateSource(IProducerNodeValidationContext context, string jsonKey, string key)
        {
            if (key == "owner")
            {
                context.ErrorAt(
                    "tracking-key-reserved",
                    jsonKey,
                    "owner - ключ владельца графа, его выдаёт сам запуск: дай другое имя");
            }
        }

        // PORTED_RVA: 0x5f20574
        private static void ValidateOwnerRead(IProducerNodeValidationContext context, string jsonKey, bool ownerAllowed)
        {
            if (!ownerAllowed)
            {
                context.ErrorAt(
                    "tracking-key-owner",
                    jsonKey,
                    "События владельца сюда не приходят: нода ловит только тех, кому ключ выдали Spawn Avatar или Find");
                return;
            }

            if (context.Producer == null)
            {
                return;
            }

            if (!HasOwner(ProducerGraphKinds.Of(context.Producer)))
            {
                context.ErrorAt(
                    "tracking-key-owner",
                    jsonKey,
                    "У квеста нет владельца, owner никого не найдёт: выбери ключ, который выдают Spawn Avatar или Find");
            }
        }

        // PORTED_RVA: 0x5f207c8
        private static HashSet<string> CollectSourceKeys(IProducerDescription producer)
        {
            HashSet<string> result = new HashSet<string>(StringComparer.Ordinal);
            foreach (IProducerTaskDescription task in producer.Tasks)
            {
                if (task == null)
                {
                    continue;
                }

                foreach (MemberInfo member in GetSourceMembers(task.GetType()))
                {
                    string key = ReadKey(member, task);
                    if (!string.IsNullOrEmpty(key))
                    {
                        result.Add(key);
                    }
                }
            }

            return result;
        }

        // PORTED_RVA: 0x5f20fb0
        private static string ReadKey(MemberInfo member, object task)
        {
            object value = member is PropertyInfo prop ? prop.GetValue(task) : member is FieldInfo field ? field.GetValue(task) : null;
            if (value is ProducerInput<string> input)
            {
                return input.FallbackValue;
            }

            return value as string;
        }
    }
}
