// PORTED_CLASS: LocalPackages.Producer.Runtime.SpawnedEntity
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Users;

namespace LocalPackages.Producer.Runtime
{
    public sealed class SpawnedEntity
    {
        // PORTED_RVA: 0x5f1ada4
        // PORTED_RVA: 0x5f1adac
        public string NodeId { get; set; }

        // PORTED_RVA: 0x5f1adb4
        // PORTED_RVA: 0x5f1adbc
        public string Group { get; set; }

        // PORTED_RVA: 0x5f1adc4
        // PORTED_RVA: 0x5f1adcc
        public bool CleanupOnEnd { get; set; }

        // PORTED_RVA: 0x5f1add4
        // PORTED_RVA: 0x5f1addc
        public bool CleanupOnLeave { get; set; }

        // PORTED_RVA: 0x5f1ade4
        // PORTED_RVA: 0x5f1adec
        public bool Killed { get; set; }

        // PORTED_RVA: 0x5f1adf4
        // PORTED_RVA: 0x5f1adfc
        public string LocationId { get; set; }

        // PORTED_RVA: 0x5f1ae04
        // PORTED_RVA: 0x5f1ae0c
        public string Uid { get; set; }

        // PORTED_RVA: 0x5f1ae14
        // PORTED_RVA: 0x5f1ae1c
        public IDictionary<string, object> Data { get; set; }

        // PORTED_RVA: 0x5f1ae24
        // PORTED_RVA: 0x5f1ae2c
        public LocationModel Location { get; set; }

        // PORTED_RVA: 0x5f1ae34
        public SpawnedEntity()
        {
        }
    }
}
