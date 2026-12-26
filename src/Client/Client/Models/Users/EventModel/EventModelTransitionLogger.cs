// PORTED_CLASS: Client.Models.Users.EventModel.EventModelTransitionLogger
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;

namespace Client.Models.Users.EventModel
{
    public static class EventModelTransitionLogger
    {
        public enum Kind
        {
            Init = 0,
            Dispose = 1,
            ResetByVersion = 2,
            ResetByExpiredTimer = 3,
            ResetByManual = 4,
            ResetByForceReward = 5,
        }

        // PORTED_CLASS: Client.Models.Users.EventModel.EventModelTransitionLogger.Entry
        public readonly struct Entry
        {
            public readonly string TimeStamp;
            public readonly Kind Kind;
            public readonly string Reason;

            // PORTED_RVA: 0x4a25848
            public Entry(string timeStamp, Kind kind, string reason)
            {
                TimeStamp = timeStamp;
                Kind = kind;
                Reason = reason;
            }
        }

        private const int Capacity = 100;
        private static Kind? _causeOverride;

        // PORTED_RVA: 0x4a2564c
        // PORTED_RVA: 0x4a25694
        public static int Version { get; private set; }

        // PORTED_RVA: 0x4a256e0
        public static void Log(string modelId, Kind kind)
        {
        }

        // PORTED_RVA: 0x4a256e4
        public static IReadOnlyList<Entry> Get(string modelId)
        {
            return Array.Empty<Entry>();
        }

        // PORTED_RVA: 0x4a25778
        public static void Clear(string modelId)
        {
        }

        // PORTED_RVA: 0x4a2577c
        public static void OverrideCause(Kind kind)
        {
            _causeOverride = kind;
        }

        // PORTED_RVA: 0x4a257fc
        public static void ClearCauseOverride()
        {
            _causeOverride = null;
        }

        // PORTED_RVA: 0x4a25844
        private static void ResetOnEnterPlay()
        {
        }
    }
}
