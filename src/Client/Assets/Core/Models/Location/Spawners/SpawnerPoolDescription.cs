// PORTED_CLASS: Assets.Core.Models.Location.Spawners.SpawnerPoolDescription
using System;
using System.Collections;
using System.Collections.Generic;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.Location.Spawners
{
    public sealed class SpawnerPoolDescription
    {
        public const string JsonKey = "pools";
        public const string SpawnerOwner = "Spawner";
        public const string BookOwner = "Spawner pool";
        public const string PoolKey = "pool";
        private const string _weightKey = "weight";
        private const string _avatarsKey = "avatars";
        private const string _avatarKey = "avatar";
        private const string _commonType = "common";
        private const double _defaultWeight = 1d;
        private const int _singleAvatarAmount = 1;
        // PORTED_RVA: 0x5d1c25c
        private static readonly string[] _noParseIssues = Array.Empty<string>();
        private static readonly SpawnerPoolRowDescription[] _noRows = Array.Empty<SpawnerPoolRowDescription>();

        // PORTED_RVA: 0x5d1a654
        public double Weight { get; }
        // PORTED_RVA: 0x5d1a65c
        public bool IsEmpty { get; }
        // PORTED_RVA: 0x5d1a664
        public string PoolId { get; }
        // PORTED_RVA: 0x5d1a66c
        public IReadOnlyList<SpawnerPoolRowDescription> Rows { get; }
        // PORTED_RVA: 0x5d1a674
        public IReadOnlyList<string> ParseIssues { get; }
        // PORTED_RVA: 0x5d1a67c
        public int BookIssueCount { get; }

        // PORTED_RVA: 0x5d1a684
        public bool IsFromBook => !string.IsNullOrEmpty(PoolId);

        // PORTED_RVA: 0x5d1a6a4
        private SpawnerPoolDescription(double weight, bool isEmpty, string poolId, IReadOnlyList<SpawnerPoolRowDescription> rows, IReadOnlyList<string> parseIssues, int bookIssueCount = 0)
        {
            Weight = weight;
            IsEmpty = isEmpty;
            PoolId = poolId;
            Rows = rows;
            ParseIssues = parseIssues;
            BookIssueCount = bookIssueCount;
        }

        // PORTED_RVA: 0x5d19a58
        public static SpawnerPoolDescription WithUnknownType(SpawnerPoolDescription pool, string ownerKind, string owner, string type)
        {
            List<string> issues = new List<string>(pool.ParseIssues.Count + 1);
            for (int i = 0; i < pool.ParseIssues.Count; i++)
            {
                issues.Add(pool.ParseIssues[i]);
            }
            IgnoreValue(ownerKind, owner, issues, "a pool is typed '" + type + "', which is not a pool type, and the pool is read as 'simple'");
            return new SpawnerPoolDescription(pool.Weight, pool.IsEmpty, pool.PoolId, pool.Rows, issues, pool.BookIssueCount);
        }

        // PORTED_RVA: 0x5d190b8
        public static SpawnerPoolDescription FromEmpty(string ownerKind, string owner, IDictionary<string, object> descrNode)
        {
            double weight = descrNode.GetDouble(_weightKey, _defaultWeight);
            bool hasAvatars = descrNode.ContainsKey(_avatarsKey) || descrNode.ContainsKey(_avatarKey);
            bool hasPool = descrNode.ContainsKey(PoolKey);
            if (!hasAvatars && !hasPool)
            {
                return new SpawnerPoolDescription(weight, true, string.Empty, _noRows, _noParseIssues);
            }
            List<string> issues = new List<string>(2);
            if (hasAvatars)
            {
                IgnoreValue(ownerKind, owner, issues, "a pool is typed as empty and still names avatars, and the avatars are ignored");
            }
            if (hasPool)
            {
                string ignoredPool = descrNode.GetString(PoolKey, string.Empty);
                IgnoreValue(ownerKind, owner, issues, "a pool is typed as empty and still names pool '" + ignoredPool + "', and the reference is ignored — a typed empty pool has no id, so no ceiling counts it");
            }
            return new SpawnerPoolDescription(weight, true, string.Empty, _noRows, issues);
        }

        // PORTED_RVA: 0x5d1949c
        public static SpawnerPoolDescription FromBook(string ownerKind, string owner, string poolId, IDictionary<string, object> descrNode, bool singlePlace)
        {
            double weight = descrNode.GetDouble(_weightKey, _defaultWeight);
            if (!References.Instance.SpawnerPools.TryGetValue(poolId, out SpawnerPoolBookDescription book))
            {
                List<string> missingIssues = new List<string>(1);
                IgnoreValue(ownerKind, owner, missingIssues, "pool '" + poolId + "' is not in spawner_pools, and nobody is spawned from it");
                return new SpawnerPoolDescription(weight, false, poolId, _noRows, missingIssues);
            }
            IReadOnlyList<string> issues = book.ParseIssues;
            if (singlePlace && !FitsSinglePlace(book.Rows))
            {
                List<string> extendedIssues = new List<string>(book.ParseIssues.Count + 1);
                for (int i = 0; i < book.ParseIssues.Count; i++)
                {
                    extendedIssues.Add(book.ParseIssues[i]);
                }
                IgnoreValue(ownerKind, owner, extendedIssues, "pool '" + poolId + "' asks for more than one character on a spawner that offers exactly one place, and the extra characters have nowhere to stand");
                issues = extendedIssues;
            }
            return new SpawnerPoolDescription(weight, book.IsEmpty, poolId, book.Rows, issues, book.ParseIssues.Count);
        }

        // PORTED_RVA: 0x5d1a7d8
        private static bool FitsSinglePlace(IReadOnlyList<SpawnerPoolRowDescription> rows)
        {
            if (rows.Count > 1)
            {
                return false;
            }
            if (rows.Count == 0)
            {
                return true;
            }
            return rows[0].HasSimpleAmount && rows[0].SimpleAmount < 2;
        }

        // PORTED_RVA: 0x5d1a0d0
        public static SpawnerPoolDescription FromAvatars(string ownerKind, string owner, IDictionary<string, object> descrNode)
        {
            IDictionary<string, object> avatars = descrNode.TryGetNode(_avatarsKey);
            List<SpawnerPoolRowDescription> rows = new List<SpawnerPoolRowDescription>(avatars.Count);
            List<string> issues = new List<string>(0);
            foreach (string avatarId in avatars.Keys)
            {
                AddRows(ownerKind, owner, avatarId, avatars[avatarId], rows, issues);
            }
            double weight = descrNode.GetDouble(_weightKey, _defaultWeight);
            return new SpawnerPoolDescription(weight, false, string.Empty, rows, Freeze(issues));
        }

        // PORTED_RVA: 0x5d1afe0
        public static SpawnerPoolDescription FromSingleAvatar(string ownerKind, string owner, IDictionary<string, object> descrNode)
        {
            List<SpawnerPoolRowDescription> rows = new List<SpawnerPoolRowDescription>(1);
            List<string> issues = new List<string>(0);
            if (descrNode.TryGetValue(_avatarKey, out object rawAvatar))
            {
                AddSingleRow(ownerKind, owner, rawAvatar, rows, issues);
            }
            double weight = descrNode.GetDouble(_weightKey, _defaultWeight);
            return new SpawnerPoolDescription(weight, false, string.Empty, rows, Freeze(issues));
        }

        // PORTED_RVA: 0x5d1af60
        private static IReadOnlyList<string> Freeze(List<string> issues)
        {
            return issues.Count < 1 ? (IReadOnlyList<string>)_noParseIssues : issues;
        }

        // PORTED_RVA: 0x5d1b47c
        private static void SkipRow(string ownerKind, string ownerId, List<string> issues, string reason)
        {
            issues.Add(reason);
        }

        // PORTED_RVA: 0x5d1a730
        private static void IgnoreValue(string ownerKind, string ownerId, List<string> issues, string reason)
        {
            issues.Add(reason);
        }

        // PORTED_RVA: 0x5d1a9c8
        private static void AddRows(string ownerKind, string owner, string avatarId, object rawValue, List<SpawnerPoolRowDescription> rows, List<string> issues)
        {
            if (rawValue is IDictionary<string, object> dict)
            {
                AddRow(ownerKind, owner, avatarId, dict, rows, issues);
                return;
            }
            if (rawValue is IEnumerable enumerable && !(rawValue is string))
            {
                int count = 0;
                foreach (object entry in enumerable)
                {
                    count++;
                    if (entry is IDictionary<string, object> entryDict)
                    {
                        AddRow(ownerKind, owner, avatarId, entryDict, rows, issues);
                    }
                    else
                    {
                        SkipRow(ownerKind, owner, issues, "avatar '" + avatarId + "' has a pool entry that is neither an amount nor a character description");
                    }
                }
                if (count == 0)
                {
                    SkipRow(ownerKind, owner, issues, "avatar '" + avatarId + "' has an empty list of characters");
                }
                return;
            }
            if (TryReadAmount(ownerKind, owner, avatarId, rawValue, issues, out int amount))
            {
                rows.Add(BuildRow(avatarId, amount));
            }
        }

        // PORTED_RVA: 0x5d1b228
        private static void AddSingleRow(string ownerKind, string owner, object rawAvatar, List<SpawnerPoolRowDescription> rows, List<string> issues)
        {
            if (rawAvatar is IDictionary<string, object> node)
            {
                string id = node.GetString("id", string.Empty);
                if (string.IsNullOrEmpty(id))
                {
                    issues.Add("the single avatar is described as an object without an 'id'");
                    return;
                }
                Dictionary<string, object> patched = WithAmount(ownerKind, owner, id, node, issues);
                AddRow(ownerKind, owner, id, patched, rows, issues);
                return;
            }
            if (rawAvatar is string avatarId && !string.IsNullOrEmpty(avatarId))
            {
                rows.Add(BuildRow(avatarId, _singleAvatarAmount));
                return;
            }
            issues.Add("the single avatar is neither an id string nor a character description");
        }

        // PORTED_RVA: 0x5d1b524
        private static void AddRow(string ownerKind, string owner, string avatarId, IDictionary<string, object> node, List<SpawnerPoolRowDescription> rows, List<string> issues)
        {
            if (!node.TryGetValue("amount", out object rawAmount))
            {
                SkipRow(ownerKind, owner, issues, "avatar '" + avatarId + "' has a pool row without an 'amount'");
                return;
            }
            LocationCharacterDescription character = LocationCharacterDescriptions.Build(avatarId, node);
            if (character is CustomLocationCharacterDescription custom && string.IsNullOrEmpty(custom.Behaviour))
            {
                SkipRow(ownerKind, owner, issues, "avatar '" + avatarId + "' is described as custom without a behaviour, and spawning it throws");
                return;
            }
            if (rawAmount is IDictionary<string, object>)
            {
                rows.Add(new SpawnerPoolRowDescription(character));
            }
            else if (TryReadAmount(ownerKind, owner, avatarId, rawAmount, issues, out int amount))
            {
                rows.Add(new SpawnerPoolRowDescription(character, amount));
            }
        }

        // PORTED_RVA: 0x5d1b8e0
        private static SpawnerPoolRowDescription BuildRow(string avatarId, int amount)
        {
            Dictionary<string, object> node = new Dictionary<string, object>();
            node.Add("type", _commonType);
            node.Add("amount", amount);
            return new SpawnerPoolRowDescription(LocationCharacterDescriptions.Build(avatarId, node), amount);
        }

        // PORTED_RVA: 0x5d1ba24
        private static Dictionary<string, object> WithAmount(string ownerKind, string owner, string avatarId, IDictionary<string, object> node, List<string> issues)
        {
            Dictionary<string, object> copy = new Dictionary<string, object>(node.Count + 1);
            foreach (KeyValuePair<string, object> kvp in node)
            {
                copy[kvp.Key] = kvp.Value;
            }
            if (copy.TryGetValue("amount", out object rawAmount) && !IsSingleAmount(rawAmount))
            {
                if (TryConvertAmount(rawAmount, out int requested))
                {
                    IgnoreValue(ownerKind, owner, issues, "avatar '" + avatarId + "' asks for " + requested + " characters on a spawner that offers exactly one place, and the amount is forced to " + _singleAvatarAmount);
                }
                else
                {
                    IgnoreValue(ownerKind, owner, issues, "avatar '" + avatarId + "' has an amount that is not a plain number on a spawner that offers exactly one place, and the amount is forced to " + _singleAvatarAmount);
                }
            }
            copy["amount"] = _singleAvatarAmount;
            return copy;
        }

        // PORTED_RVA: 0x5d1c0bc
        private static bool IsSingleAmount(object rawValue)
        {
            return TryConvertAmount(rawValue, out int amount) && amount == _singleAvatarAmount;
        }

        // PORTED_RVA: 0x5d1b7fc
        private static bool TryReadAmount(string ownerKind, string owner, string avatarId, object rawValue, List<string> issues, out int amount)
        {
            bool ok = TryConvertAmount(rawValue, out amount);
            if (!ok)
            {
                SkipRow(ownerKind, owner, issues, "avatar '" + avatarId + "' has an amount that is not a number");
            }
            return ok;
        }

        // PORTED_RVA: 0x5d1c134
        private static bool TryConvertAmount(object rawValue, out int amount)
        {
            amount = 0;
            if (rawValue == null || rawValue is bool || rawValue is IDictionary<string, object>)
            {
                return false;
            }
            try
            {
                amount = Convert.ToInt32(rawValue);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
