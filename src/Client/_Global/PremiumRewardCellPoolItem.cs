// PORTED_CLASS: PremiumRewardCellPoolItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;

public sealed class PremiumRewardCellPoolItem : global::Assets.Core.GameCache.SinglePoolItemController
{
    public global::Assets.Core.Game.Dialogs.TrophyRoad.TrophyRoadPartRewardCell RewardCell;
    public global::Assets.Core.Game.Dialogs.TrophyRoad.Premium.PremiumRewardsListItemViewHolder OsaViewHolder { get; private set; }

    // PORTED_RVA: 0x44c6db4
    public PremiumRewardCellPoolItem()
    {
    }

    // PORTED_RVA: 0x44c6d38
    public void Init(global::Assets.Core.Manager.GameManager manager)
    {
        if (!IsInited)
        {
            ManagerInit(manager);
        }
        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true);
        }
    }

    // PORTED_RVA: 0x44c6d70
    public override void Prepare()
    {
        RewardCell.Hide();
        gameObject.SetSafeActive(false);
        State = false;
    }
}
