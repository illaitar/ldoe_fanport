// PORTED_CLASS: LdoeClient.Models.Battle.BuilderValidationModel
using Models.BattleType;

namespace LdoeClient.Models.Battle
{
    public class BuilderValidationModel : IBuilderValidationModel
    {
        private readonly IBattleModel _battleModel;
        private readonly IBattleWorldModel _battleWorldModel;

        // PORTED_RVA: 0x8a04248
        public bool IsBuilderAvailable =>
            _battleModel.CurrentBattleType == BattleType.Apartment
            && _battleWorldModel.SyncLocationModel != null
            && _battleWorldModel.SyncLocationModel.IsBuilderAvailable;

        // PORTED_RVA: 0x8a04204
        public BuilderValidationModel(IBattleModel battleModel, IBattleWorldModel battleWorldModel)
        {
            _battleModel = battleModel;
            _battleWorldModel = battleWorldModel;
        }
    }
}
