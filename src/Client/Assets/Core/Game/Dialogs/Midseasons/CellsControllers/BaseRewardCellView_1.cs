// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.CellsControllers.BaseRewardCellView`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;

namespace Assets.Core.Game.Dialogs.Midseasons.CellsControllers
{
    public abstract class BaseRewardCellView<TContainer> : IRewardCellView where TContainer : CellRewardItemContainer
    {
        protected readonly GameManager _manager;
        protected readonly TContainer _container;

        // PORTED_RVA: 0x7e74430
        protected BaseRewardCellView(GameManager manager, TContainer container)
        {
            _manager = manager;
            _container = container;
        }

        // PORTED_RVA: 0x7e74474
        public void Draw()
        {
            OnDraw();
        }

        // PORTED_RVA: 0x7e74480
        public void Clear()
        {
            OnClear();
        }

        // PORTED_RVA: 0x7e7448c
        protected void SetIcon(string iconId)
        {
            _container.Icon.sprite = _manager.LoadManager.GetSprite(iconId);
        }

        protected abstract void OnDraw();

        // PORTED_RVA: 0x7e744d0
        protected virtual void OnClear()
        {
        }

        // PORTED_RVA: 0x7e744d4
        public static IRewardCellView BuildRewardCellView(GameManager manager, TContainer container, params object[] args)
        {
            if (args.Length != 0)
            {
                object arg = args[0];
                if (arg is WeaponInventoryStack weaponStack)
                {
                    return new WeaponInventoryStackCellRewardView(manager, container, weaponStack);
                }

                if (arg is IInventoryStack stack)
                {
                    return new InventoryStackCellRewardView(manager, container, stack);
                }

                if (arg is SingleRewardInfo rewardInfo)
                {
                    return new ResourceCellRewardView(manager, container, rewardInfo);
                }

                if (arg is IResource resource)
                {
                    return new SimpleResourceCellView(manager, container, resource);
                }

                if (arg is IReward reward)
                {
                    return new CellRewardView(manager, container, reward);
                }
            }

            return new EmptyCellRewardView(manager, container);
        }
    }
}
