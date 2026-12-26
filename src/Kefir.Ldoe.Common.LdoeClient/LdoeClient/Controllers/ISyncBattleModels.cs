// PORTED_CLASS: LdoeClient.Controllers.ISyncBattleModels
using LdoeClient.Models.Builder;
using LdoeClient.Models.HidingZoneGridModel;
using LdoeClient.Models.PvpChestOpenModel;

namespace LdoeClient.Controllers
{
    public interface ISyncBattleModels
    {
        IBuilderSkinsModel BuilderSkinsModel { get; }
        IBuilderRoomsSkinPredictionModel BuilderSkinsPredictionModel { get; }
        IBuilderFurnituresModel BuilderFurnituresModel { get; }
        IHidingZoneGridModel HidingZoneGridModel { get; }
        IPvpChestOpenModel PvpChestOpenModel { get; }
        IPvpChestSetOpenModel PvpChestSetOpenModel { get; }
    }
}
