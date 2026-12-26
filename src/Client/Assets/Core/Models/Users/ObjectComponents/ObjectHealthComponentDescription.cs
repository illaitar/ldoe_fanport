// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.ObjectHealthComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.DataItems;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class ObjectHealthComponentDescription : LocationIntObjectComponentDescription
    {
        // PORTED_RVA: 0x5fb57d8
        public bool ShowHpBar { get; }

        // PORTED_RVA: 0x5fb57e0
        public float HpBarOffset { get; }

        // PORTED_RVA: 0x5fb57e8
        public string HpBarPrefabPoolId { get; }

        // PORTED_RVA: 0x5fb57f0
        public bool SetVisualStateOnInit { get; }

        // PORTED_RVA: 0x5fb57f8
        public bool DontSaveWhenHpIsZero { get; }

        // PORTED_RVA: 0x5fb5800
        public List<DamageSource> AllowedDamageSources { get; }

        // PORTED_RVA: 0x5fb5808
        public ObjectHealthComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ShowHpBar = descrNode.GetBool("show_hp_bar", false);
            HpBarOffset = descrNode.GetFloat("hp_bar_offset", 1.5f);
            HpBarPrefabPoolId = descrNode.GetString("hp_bar_prefab_pool_id", "location_object_hp_bar");
            SetVisualStateOnInit = descrNode.GetBool("set_visual_state_on_init", false);
            DontSaveWhenHpIsZero = descrNode.GetBool("dont_save_when_hp_is_zero", false);
            AllowedDamageSources = descrNode.GetEnumList<DamageSource>("allowed_damage_sources");
        }

        // PORTED_RVA: 0x5fb59b8
        public int Change(LocationModel location, LocationObjectModel objectModel, int dif, DamageSource source = DamageSource.Other)
        {
            DataItem<int> locationResource = GetLocationResource(location, objectModel);
            if (AllowedDamageSources == null || AllowedDamageSources.Count <= 0 || AllowedDamageSources.Contains(source))
            {
                int value = locationResource.GetValue() + dif;
                int clamped = value > 0 ? value : 0;
                locationResource.SetValue(clamped);
                if (value <= 0 && DontSaveWhenHpIsZero)
                {
                    MarkObjectNonSerializable(location, objectModel);
                }
                return clamped;
            }
            return locationResource.GetValue();
        }

        // PORTED_RVA: 0x5fb5ad8
        private void MarkObjectNonSerializable(LocationModel location, LocationObjectModel objectModel)
        {
            if (objectModel.IsSerializable)
            {
                objectModel.SetSerializable(false);
                location.AddLocationObjectToRemoveOnLeaveLocationList(objectModel);
            }
        }
    }
}
