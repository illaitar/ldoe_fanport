// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.PaintingPricePanelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class PaintingPricePanelController : ControllerBase
    {
        public PaintingPricePanelContainer Container;
        private KeyValuePair<string, int> _patternViewPaint;
        private Player _player;

        // PORTED_RVA: 0x5273c88
        public void Init(KeyValuePair<string, int> patternViewPaint, Player player, string inventoriesGetterId)
        {
            _player = player;
            _patternViewPaint = patternViewPaint;
            int spriteCount = GetSpriteCount(inventoriesGetterId);
            string format = spriteCount < patternViewPaint.Value ? "<color=\"red\">{0}</color>/{1}" : "{0}/{1}";
            Container.Amount.SetText(string.Format(format, spriteCount, patternViewPaint.Value));
            Container.Amount.richText = true;
            string spriteName = References.Instance.InventoryStackViews[_patternViewPaint.Key].Sprite;
            Container.Icon.sprite = GameManager.Instance.LoadManager.GetSprite(spriteName);
            Container.Root.SetSafeActive(true);
        }

        // PORTED_RVA: 0x5273ef8
        private int GetSpriteCount(string inventoriesGetterId)
        {
            return _player.References.InventoriesGetters[inventoriesGetterId].InventoriesGetter
                .GetInventories(_player)
                .Sum(context => context.Inventories.GetStackAmount(_patternViewPaint.Key));
        }

        // PORTED_RVA: 0x52740d0
        public override void Dispose()
        {
            Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x52740f0
        public PaintingPricePanelController()
        {
        }
    }
}
