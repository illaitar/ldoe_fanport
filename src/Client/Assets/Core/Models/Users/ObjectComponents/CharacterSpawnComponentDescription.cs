// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.CharacterSpawnComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class CharacterSpawnComponentDescription : ObjectComponentDescription
    {
        // PORTED_RVA: 0x5faedd8
        public string Avatar { get; }

        // PORTED_RVA: 0x5faede0
        public string InitBehaviourId { get; }

        // PORTED_RVA: 0x5faede8
        public string ActivationBehaviourId { get; }

        // PORTED_RVA: 0x5faedf0
        public IDictionary<string, object> ActivationRequestData { get; }

        // PORTED_RVA: 0x5faedf8
        public IDictionary<string, object> CharacterSpawnedData { get; }

        // PORTED_RVA: 0x5faee00
        public IDictionary<string, object> CharacterActivatedData { get; }

        // PORTED_RVA: 0x5faee08
        public CharacterSpawnComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Avatar = descrNode.GetString("avatar", string.Empty);
            InitBehaviourId = descrNode.GetString("init_behaviour_id", string.Empty);
            ActivationBehaviourId = descrNode.GetString("activation_behaviour_id", string.Empty);
            ActivationRequestData = RawNodeDetacher.DetachRawNode(descrNode.GetNode("activation_request_data"));
            CharacterSpawnedData = RawNodeDetacher.DetachRawNode(descrNode.GetNode("character_spawned_data"));
            CharacterActivatedData = RawNodeDetacher.DetachRawNode(descrNode.GetNode("character_activated_data"));
        }

        // PORTED_RVA: 0x5faeffc
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5faf000
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
