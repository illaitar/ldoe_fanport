// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.AddFoundationsReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Grade;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class AddFoundationsReward : Reward
    {
        private readonly string _buildingId;
        private readonly int _startXCoord;
        private readonly int _startYCoord;
        private readonly int _endXCoord;
        private readonly int _endYCoord;
        private readonly bool _ignoreBuildPrice;

        // PORTED_RVA: 0x46d1ab4
        public AddFoundationsReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _buildingId = descrNode.GetString("building_id", "");
            _startXCoord = descrNode.GetInt("start_x_coord");
            _startYCoord = descrNode.GetInt("start_y_coord");
            _endXCoord = descrNode.GetInt("end_x_coord");
            _endYCoord = descrNode.GetInt("end_y_coord");
            _ignoreBuildPrice = descrNode.GetBool("ignore_build_price");
        }

        // PORTED_RVA: 0x46d1c40
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = (LocationModel)entity;
            IEntity player = arguments.GetEntity("player");
            IGradableBuildingDescription description = GetDescription();
            GetGradeIndex(description);
            for (int x = _startXCoord; x < _endXCoord; x++)
            {
                for (int y = _startYCoord; y < _endYCoord; y++)
                {
                    int gradeIndex = GetGradeIndex(description);
                    location.BuilderModel.BuildGradeFoundation(player, x, y, description, gradeIndex, true, _ignoreBuildPrice);
                }
            }
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x46d1ea4
        private IGradableBuildingDescription GetDescription()
        {
            List<IGradableBuildingDescription> list = new List<IGradableBuildingDescription>();
            list.AddRange(References.Instance.BuilderFoundaments.Values);
            list.AddRange(References.Instance.BuilderWalls.Values);
            foreach (IGradableBuildingDescription building in list)
            {
                foreach (IGradeDescription grade in building.Grades)
                {
                    if (grade.Id == _buildingId)
                    {
                        return building;
                    }
                }
            }
            return list[0];
        }

        // PORTED_RVA: 0x46d24f0
        private int GetGradeIndex(IGradableBuildingDescription description)
        {
            int index = 0;
            foreach (IGradeDescription grade in description.Grades)
            {
                if (grade.Id == _buildingId)
                {
                    return index;
                }
                index++;
            }
            return 0;
        }
    }
}
