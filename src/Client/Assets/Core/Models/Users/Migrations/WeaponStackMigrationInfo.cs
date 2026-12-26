// PORTED_CLASS: Assets.Core.Models.Users.Migrations.WeaponStackMigrationInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    internal class WeaponStackMigrationInfo
    {
        // PORTED_RVA: 0x603b38c
        // PORTED_RVA: 0x603b394
        public string Stack { get; private set; }

        // PORTED_RVA: 0x603b39c
        // PORTED_RVA: 0x603b3a4
        public string Slots { get; private set; }

        // PORTED_RVA: 0x603b3ac
        // PORTED_RVA: 0x603b3b4
        public int OldDurability { get; private set; }

        // PORTED_RVA: 0x603b3bc
        // PORTED_RVA: 0x603b3c4
        public int CurrentDurability { get; private set; }

        // PORTED_RVA: 0x603b3cc
        // PORTED_RVA: 0x603b3d4
        public float MoveSpeedModification { get; private set; }

        // PORTED_RVA: 0x603a5e8
        public WeaponStackMigrationInfo(IDictionary<string, object> node)
        {
            Stack = node.GetString("stack", "");
            Slots = node.GetString("slots", "");
            OldDurability = node.GetInt("old_durability", 0);
            CurrentDurability = node.GetInt("current_durability", 0);
            MoveSpeedModification = node.GetFloat("move_speed_modification", 0f);
        }
    }
}
