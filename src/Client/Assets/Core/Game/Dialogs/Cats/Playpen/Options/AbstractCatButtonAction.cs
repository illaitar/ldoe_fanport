// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Playpen.Options.AbstractCatButtonAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Game.Dialogs.Cats.Playpen.Options
{
    public abstract class AbstractCatButtonAction : ICatButtonAction
    {
        protected readonly GameManager _manager;
        protected CatInventoryStackBase _catStack;

        public abstract string Id { get; }
        public abstract bool IsActive { get; }

        // PORTED_RVA: 0x5289694
        protected AbstractCatButtonAction(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x52896c4
        public void SetCatStack(CatInventoryStackBase catStack)
        {
            _catStack = catStack;
        }

        public abstract void Do();
    }
}
