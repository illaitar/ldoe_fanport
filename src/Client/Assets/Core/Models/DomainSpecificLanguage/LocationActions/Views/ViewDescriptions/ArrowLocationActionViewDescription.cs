// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.ArrowLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class ArrowLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x46680cc
        public float AttachDepth { get; }

        // PORTED_RVA: 0x46680d4
        public float AttachTime { get; }

        // PORTED_RVA: 0x46680dc
        public float AttachHeight { get; }

        // PORTED_RVA: 0x46680e4
        public string RicochetObjectKey { get; }

        // PORTED_RVA: 0x46680ec
        public string AttachObjectKey { get; }

        // PORTED_RVA: 0x46680f4
        public string FlyObjectKey { get; }

        // PORTED_RVA: 0x46680fc
        public ArrowLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            AttachDepth = descrNode.GetFloat("attach_depth");
            AttachTime = descrNode.GetFloat("attach_time");
            AttachHeight = descrNode.GetFloat("attach_height");
            RicochetObjectKey = descrNode.GetString("ricochet_object_key", string.Empty);
            AttachObjectKey = descrNode.GetString("attach_object_key", string.Empty);
            FlyObjectKey = descrNode.GetString("fly_object_key", string.Empty);
        }
    }
}
