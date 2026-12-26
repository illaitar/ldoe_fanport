// PORTED_CLASS: Assets.Core.Game.Battle.Location.Triggers.SimpleBunkerTriggerController
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Triggers
{
    public class SimpleBunkerTriggerController : UseTriggerController
    {
        public string SoundEffect;
        public SfxInstanceController Sfx;
        public Transform SoundSource;

        // PORTED_RVA: 0x4ac2724
        public override string ControllerTag => "bunker_simple";

        // PORTED_RVA: 0x4ac2764
        public override void Init(GameManager manager, BattleController battleController, LocationModel location, string triggerId, string requirementId, string playerRequirementId, int coords)
        {
            base.Init(manager, battleController, location, triggerId, requirementId, playerRequirementId, coords);
            _locationObject.SetAsPrimitiveProperty("trigger_id", Trigger);
        }

        // PORTED_RVA: 0x4ac2830
        public override bool CheckUse(CharacterModel model = default)
        {
            return !Location.CheckTrigger(Trigger);
        }

        // PORTED_RVA: 0x4ac2860
        public void Use()
        {
            if (string.IsNullOrEmpty(Trigger))
            {
                return;
            }
            Location.SetTrigger(Trigger, true);
            if (!string.IsNullOrEmpty(SoundEffect) && !(SoundSource == null))
            {
                if (Sfx != null)
                {
                    Sfx.Play();
                }
                Manager.SoundManager.PlaySound(SoundEffect, SoundSource, true, 0f);
            }
        }

        // PORTED_RVA: 0x4ac254c
        public SimpleBunkerTriggerController()
        {
        }
    }
}
