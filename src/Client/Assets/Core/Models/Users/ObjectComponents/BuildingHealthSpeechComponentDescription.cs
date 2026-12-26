// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.BuildingHealthSpeechComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public sealed class BuildingHealthSpeechComponentDescription : ObjectComponentDescription, IBuildingComponentDescription, IObjectComponentDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5fadffc
        public string Speech { get; }

        // PORTED_RVA: 0x5fae004
        public int Step { get; }

        // PORTED_RVA: 0x5fae00c
        public float Duration { get; }

        // PORTED_RVA: 0x5fae014
        public BuildingHealthSpeechComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Speech = descrNode.GetString("speech", string.Empty);
            Step = descrNode.GetInt("step", 25);
            Duration = descrNode.GetFloat("duration", 4f);
        }

        // PORTED_RVA: 0x5fae134
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fae138
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
