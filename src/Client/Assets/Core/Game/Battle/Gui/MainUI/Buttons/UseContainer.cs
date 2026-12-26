// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.UseContainer
using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class UseContainer : PushButtonContainer
    {
        public Image IconSprite;
        [Space]
        public Sprite WorkbenchSprite;
        public Sprite DropSprite;
        public Sprite DefaultSprite;
        public Sprite TraderSprite;
        public Sprite C4Sprite;
        public Sprite DefecateSprite;
        public Sprite CleanlinessSprite;
        private SpriteItem _defaultSpriteItem;
        private SpriteItem _dropSpriteItem;

        // PORTED_RVA: 0x4d104b0
        public SpriteItem DefaultSpriteItem
        {
            get
            {
                if (_defaultSpriteItem == null)
                {
                    _defaultSpriteItem = new SpriteItem(DefaultSprite)
                    {
                        Color = Color.white
                    };
                }

                return _defaultSpriteItem;
            }
        }

        // PORTED_RVA: 0x4d10548
        public SpriteItem DropSpriteItem
        {
            get
            {
                if (_dropSpriteItem == null)
                {
                    _dropSpriteItem = new SpriteItem(DropSprite)
                    {
                        Color = Color.white
                    };
                }

                return _dropSpriteItem;
            }
        }

        // PORTED_RVA: 0x4d105e0
        public UseContainer()
        {
        }
    }
}
