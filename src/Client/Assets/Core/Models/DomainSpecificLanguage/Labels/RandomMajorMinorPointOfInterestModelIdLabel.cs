// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Labels.RandomMajorMinorPointOfInterestModelIdLabel
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Location;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Labels
{
    public sealed class RandomMajorMinorPointOfInterestModelIdLabel : ILabel
    {
        private readonly string _randomModelId;
        private readonly MajorMinorPointOfInterestDescription.Size? _filterBy;

        // PORTED_RVA: 0x4672604
        public RandomMajorMinorPointOfInterestModelIdLabel(IDictionary<string, object> descrNode)
        {
            _randomModelId = descrNode.GetString("random_model_id");
            _filterBy = descrNode.GetEnum<MajorMinorPointOfInterestDescription.Size>("filter_by", null);
        }

        // PORTED_RVA: 0x46726dc
        public string GetLabel(IEntity entity, IArguments arguments = default)
        {
            LocationModel location = entity.Context.Location;
            int max = _filterBy.HasValue
                ? location.ActiveMajorMinorPointsOfInterests.Count((KeyValuePair<string, MajorMinorPointOfInterestModel> x) => x.Value.Description.SizeType == _filterBy.Value)
                : location.ActiveMajorMinorPointsOfInterests.Count;

            int num = string.IsNullOrEmpty(_randomModelId)
                ? new Random(location.Seed).Next(0, max)
                : entity.Context.Player.RandomModels[_randomModelId].FromRange(0, max);

            int num2 = 0;
            foreach (MajorMinorPointOfInterestModel value in location.ActiveMajorMinorPointsOfInterests.Values)
            {
                if (!_filterBy.HasValue || value.Description.SizeType == _filterBy.Value)
                {
                    if (num2 == num)
                    {
                        return value.Description.Id;
                    }

                    num2++;
                }
            }

            return null;
        }
    }
}
