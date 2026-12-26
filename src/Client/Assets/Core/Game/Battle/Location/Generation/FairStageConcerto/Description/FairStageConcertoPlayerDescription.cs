// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Description.FairStageConcertoPlayerDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.Description
{
    public class FairStageConcertoPlayerDescription
    {
        // PORTED_RVA: 0x4b70500
        public string Type { get; }

        // PORTED_RVA: 0x4b70508
        public global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement Requirement { get; }

        // PORTED_RVA: 0x4b70510
        public global::System.Collections.Generic.List<string> SoundList { get; }

        // PORTED_RVA: 0x4b70518
        public global::System.Collections.Generic.List<string> MiniSoundList { get; }

        // PORTED_RVA: 0x4b70520
        public bool IsPlayProgram { get; }

        // PORTED_RVA: 0x4b70528
        public global::UnityEngine.Vector3 BassGuitarPLayerOffset { get; }

        // PORTED_RVA: 0x4b70534
        public global::UnityEngine.Vector3 GuitarPLayerOffset { get; }

        // PORTED_RVA: 0x4b70540
        public float PauseTime { get; }

        // PORTED_RVA: 0x4b70548
        public float ConcertDuration { get; }

        // PORTED_RVA: 0x4b70550
        public string TimeSpanAmountId { get; }

        // PORTED_RVA: 0x4b70558
        public bool NeedToReload { get; }

        // PORTED_RVA: 0x4b70560
        public float SpawnDistance { get; }

        // PORTED_RVA: 0x4b70568
        public string TeleportLocationActionId { get; }

        // PORTED_RVA: 0x4b70570
        // PORTED_RVA: 0x4b70578
        public float MinTeleportDistance { get; set; }

        // PORTED_RVA: 0x4b700e0
        public FairStageConcertoPlayerDescription(global::System.Collections.Generic.IDictionary<string, object> node)
        {
            Type = node.GetString("type", "");
            NeedToReload = node.GetBool("need_to_reload");
            SpawnDistance = node.GetFloat("spawn_distance");
            MinTeleportDistance = node.GetFloat("min_teleport_spawn_distance");
            TeleportLocationActionId = node.GetString("teleport_location_action", "");
            PauseTime = node.GetFloat("pause_time", 2f);
            ConcertDuration = node.GetFloat("concert_duration");
            GuitarPLayerOffset = node.GetVector3("guitar_player_offset");
            BassGuitarPLayerOffset = node.GetVector3("bass_guitar_player_offset");
            TimeSpanAmountId = node.GetString("concert_time_span_amount", "");
            SoundList = node.GetStringList("sound_list");
            MiniSoundList = node.GetStringList("mini_sound_list");
            IsPlayProgram = node.GetBool("is_play_program");
            IDictionary<string, object> requirementNode = node.TryGetNode("requirement");
            Requirement = FactoryManager.Factory.Build<IRequirement>(requirementNode.GetString("type", ""), requirementNode);
        }
    }
}
