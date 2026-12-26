// PORTED_CLASS: Models.BattleInputController.BattleInputController
using Framework.Legacy.Ecs.Entity;
using Models.Model.BattleInputContainer;
using Models.Model.Long;
using Models.Utils;

namespace Models.BattleInputController
{
    public class BattleInputController : IBattleInputController
    {
        // PORTED_RVA: 0x8b065f4
        public long GetInputIndex(IEntity entity)
        {
            return entity.Get<ILong>("ii").Value;
        }

        // PORTED_RVA: 0x8b0673c
        public void SetInput(IEntity entity, long index, BattleInput input)
        {
            GetBattleInputContainer(entity).SetNewInput(index, input);
        }

        // PORTED_RVA: 0x8b06838
        private IBattleInputContainer GetBattleInputContainer(IEntity entity)
        {
            return entity.Get<IBattleInputContainer>("battle_input_container");
        }

        // PORTED_RVA: 0x8b06908
        public BattleInputController()
        {
        }
    }
}
