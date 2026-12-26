// PORTED_CLASS: LdoeClient.Models.GlobalMap.CurrentMapPointsModel
using System.Collections.Generic;
using Framework.Legacy.Ecs.Collection;
using LdoeClient.Models.Clan;
using LdoeClient.Models.Dormitory;
using Models.Model.MapPoint;

namespace LdoeClient.Models.GlobalMap
{
    public class CurrentMapPointsModel : ICurrentMapPointsModel
    {
        private readonly Dictionary<HomeState, IMapPointsGetter> _states = new Dictionary<HomeState, IMapPointsGetter>();

        // PORTED_RVA: 0x8993820
        public CurrentMapPointsModel(IUserModel userModel, IClanModel clanModel, DormitoryModel dormitoryModel)
        {
            _states.Add(HomeState.Slums, userModel);
            _states.Add(HomeState.Clan, clanModel);
            _states.Add(HomeState.Dormitory, dormitoryModel);
        }

        // PORTED_RVA: 0x8993920
        public IModels<IMapPoint> GetMapPoints(HomeState state)
        {
            return _states[state].MapPoints;
        }
    }
}
