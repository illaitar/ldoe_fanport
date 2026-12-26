// PORTED_CLASS: Assets.Core.Manager.LocalCommands.CatsActionSkipGrowUpLocalCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;
using Assets.Core.Models.Cats;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Manager.LocalCommands
{
    public class CatsActionSkipGrowUpLocalCommand : ActionLocalCommand
    {
        private readonly int _catIndex;

        // PORTED_RVA: 0x585b80c
        public override string Type => "cats_skip_grow_up_local_command";

        // PORTED_RVA: 0x585b84c
        public CatsActionSkipGrowUpLocalCommand(GameManager manager, IDictionary<string, object> initNode) : base(manager, initNode)
        {
            _catIndex = initNode.GetInt("cat_index", 0);
        }

        // PORTED_RVA: 0x585b8c4
        public CatsActionSkipGrowUpLocalCommand(IEntity entity, string actionDescriptionId, int catIndex) : base(entity, actionDescriptionId)
        {
            _catIndex = catIndex;
        }

        // PORTED_RVA: 0x585b8fc
        protected override void OnExecute()
        {
            CatsModel catsModel = Entity.Context.Player.CatsModel;
            if (catsModel.TryGetCatByIndex(_catIndex, out CatInventoryStackBase catStack) && catStack is KittenInventoryStack kittenInventoryStack)
            {
                double skipByAdsTimeAmount = catsModel.GetSkipByAdsTimeAmount();
                if (skipByAdsTimeAmount > 0.0)
                {
                    catsModel.ChangeKittenTimer(kittenInventoryStack, kittenInventoryStack.EndTs - skipByAdsTimeAmount);
                }
            }
        }

        // PORTED_RVA: 0x585ba48
        protected override void OnSerialize(ISerializeWriter writer)
        {
            base.OnSerialize(writer);
            writer.NextValue();
            writer.WriteKeyValue("cat_index", _catIndex);
        }
    }
}
