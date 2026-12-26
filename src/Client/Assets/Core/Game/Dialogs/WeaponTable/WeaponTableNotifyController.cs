// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponTableNotifyController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Manager;
using Assets.Core.Models.Dialogs;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.WeaponTable
{
    public class WeaponTableNotifyController : ControllerBase
    {
        [Space]
        public AlphaAnimation AlphaAnimation;
        public CustomText NotifyLabel;

        [SerializeField]
        private Color _warningColor = new Color(1f, 0.35f, 0.35f, 1f);

        [SerializeField]
        private Color _normalColor = Color.white;

        private readonly Dictionary<ModeCheckResult, string> _notify = new Dictionary<ModeCheckResult, string>();

        // PORTED_RVA: 0x4db9b58
        public void Init(GameManager manager, string contentViewId)
        {
            DialogDescription dialogDescription = manager.References.Dialogs[contentViewId];
            IDictionary<string, object> data = dialogDescription.Params;
            _notify[ModeCheckResult.None] = data.GetString("notify_none", "");
            _notify[ModeCheckResult.Locked] = data.GetString("notify_locked", "");
            _notify[ModeCheckResult.Uncompleted] = data.GetString("notify_uncompleted", "");
            _notify[ModeCheckResult.PresetApply] = data.GetString("notify_preset_apply", "");
            _notify[ModeCheckResult.PresetSave] = data.GetString("notify_preset_save", "");
            _notify[ModeCheckResult.PresetApplyToAll] = data.GetString("notify_preset_apply_to_all", "");
            _notify[ModeCheckResult.PresetHasDuplicatedModuleInSharedSlots] = data.GetString("notify_preset_has_duplicated_module_in_shared_slot", "");
            _notify[ModeCheckResult.PresetHasIncompatibleModuleInSharedSlots] = data.GetString("notify_preset_has_incompatible_module_in_shared_slot", "");
        }

        // PORTED_RVA: 0x4dbaec0
        public void ShowNotify(ModeCheckResult notifyType)
        {
            if (AlphaAnimation.IsPlaying)
            {
                return;
            }

            if (_notify.TryGetValue(notifyType, out string term))
            {
                NotifyLabel.text = LocalizationManager.GetTermTranslation(term);
                NotifyLabel.color = (uint)(notifyType - 4) < 3u ? _normalColor : _warningColor;
                AlphaAnimation.Play();
            }
        }

        // PORTED_RVA: 0x4dbfa04
        public override void Dispose()
        {
            _notify.Clear();
        }

        // PORTED_RVA: 0x4dbfa54
        public WeaponTableNotifyController()
        {
        }
    }
}
