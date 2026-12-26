// PORTED_CLASS: Assets.Core.Models.Cats.CatBreedDescription
using System.Collections.Generic;
using System.Diagnostics;
using Extensions;

namespace Assets.Core.Models.Cats
{
    public class CatBreedDescription
    {
        // PORTED_RVA: 0x5e62538
        public string BreedId { get; }

        // PORTED_RVA: 0x5e62540
        public string CatPrefabBundle { get; }

        // PORTED_RVA: 0x5e62548
        public string KittenPrefabBundle { get; }

        // PORTED_RVA: 0x5e62550
        public int DefaultCollarIndex { get; }

        // PORTED_RVA: 0x5e62558
        public string UiCatControllerId { get; }

        // PORTED_RVA: 0x5e62560
        public string UiKittenControllerId { get; }

        // PORTED_RVA: 0x5e62568
        public string CatIconId { get; }

        // PORTED_RVA: 0x5e62570
        public string KittenIconId { get; }

        // PORTED_RVA: 0x5e62578
        public string CollarIconMale { get; }

        // PORTED_RVA: 0x5e62580
        public string CollarIconFemale { get; }

        // PORTED_RVA: 0x5e62588
        public string KittenCollarIconMale { get; }

        // PORTED_RVA: 0x5e62590
        public string KittenCollarIconFemale { get; }

        // PORTED_RVA: 0x5e62598
        public int CollarPositionState { get; }

        // PORTED_RVA: 0x5e625a0
        public int KittenCollarPositionState { get; }

        // PORTED_RVA: 0x5e625a8
        public CatBreedDescription(IDictionary<string, object> node)
        {
            BreedId = node.GetString("breed_id", "");
            CatPrefabBundle = node.GetString("cat_prefab_bundle", "");
            KittenPrefabBundle = node.GetString("kitten_prefab_bundle", "");
            DefaultCollarIndex = node.GetInt("default_collar_index", -1);
            UiCatControllerId = node.GetString("ui_cat_controller_id", "");
            UiKittenControllerId = node.GetString("ui_kitten_controller_id", "");
            CatIconId = node.GetString("cat_icon_id", "");
            KittenIconId = node.GetString("kitten_icon_id", "");
            CollarIconMale = node.GetString("collar_icon_male", "");
            CollarIconFemale = node.GetString("collar_icon_female", "");
            KittenCollarIconMale = node.GetString("kitten_collar_icon_male", "");
            KittenCollarIconFemale = node.GetString("kitten_collar_icon_female", "");
            CollarPositionState = node.GetInt("collar_position_state", 0);
            KittenCollarPositionState = node.GetInt("kitten_collar_position_state", 0);
        }

        // PORTED_RVA: 0x5e62904
        [Conditional("UNITY_EDITOR")]
        private void DebugAddressables()
        {
        }
    }
}
