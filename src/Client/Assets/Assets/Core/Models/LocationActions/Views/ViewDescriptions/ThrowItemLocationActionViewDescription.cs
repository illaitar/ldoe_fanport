// PORTED_CLASS: Assets.Assets.Core.Models.LocationActions.Views.ViewDescriptions.ThrowItemLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Extensions;

namespace Assets.Assets.Core.Models.LocationActions.Views.ViewDescriptions
{
    public class ThrowItemLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        public List<string> PredictedAvatars
        {
            // PORTED_RVA: 0x53e0fe8
            get;
        }

        public float PredictionTime
        {
            // PORTED_RVA: 0x53e0ff0
            get;
        }

        public float AimOffset
        {
            // PORTED_RVA: 0x53e0ff8
            get;
        }

        public float MinPredictionDistance
        {
            // PORTED_RVA: 0x53e1000
            get;
        }

        // PORTED_RVA: 0x53e1008
        public ThrowItemLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PredictedAvatars = descrNode.GetStringList("predicted_avatars");
            PredictionTime = descrNode.GetFloat("prediction_time", 0f);
            MinPredictionDistance = descrNode.GetFloat("min_prediction_distance", 0f);
            AimOffset = descrNode.GetFloat("aim_offset", 0f);
        }
    }
}
