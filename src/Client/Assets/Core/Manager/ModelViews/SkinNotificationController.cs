// PORTED_CLASS: Assets.Core.Manager.ModelViews.SkinNotificationController
using System;
using Assets.Core.Models.Characters.Skins;
using Assets.Core.Models.PaintPatterns;
using Assets.Core.Models.Users;

namespace Assets.Core.Manager.ModelViews
{
    public class SkinNotificationController
    {
        private readonly GameManager _manager;
        private readonly Player _player;

        // PORTED_RVA: 0x584a468
        // PORTED_RVA: 0x584a518
        public event Action<TransportPattern> OnTransportSkinOpened;

        // PORTED_RVA: 0x584a5c8
        // PORTED_RVA: 0x584a678
        public event Action<CharacterSkin> OnSkinOpened;

        // PORTED_RVA: 0x584a728
        public SkinNotificationController(GameManager manager)
        {
            _manager = manager;
            _player = _manager.Player;
        }

        // PORTED_RVA: 0x584a780
        public void Init()
        {
            Attach();
        }

        // PORTED_RVA: 0x584a888
        private void NewTransportSkinOpened(TransportPattern skin)
        {
            OnTransportSkinOpened?.Invoke(skin);
        }

        // PORTED_RVA: 0x584a8a4
        private void NewSkinOpened(CharacterSkin skin)
        {
            OnSkinOpened?.Invoke(skin);
        }

        // PORTED_RVA: 0x584a784
        private void Attach()
        {
            _player.Character.Skins.NewSkinOpened += NewSkinOpened;
            _player.Transport.TransportPatterns.NewSkinOpened += NewTransportSkinOpened;
        }

        // PORTED_RVA: 0x584a8c0
        private void Detach()
        {
            _player.Character.Skins.NewSkinOpened -= NewSkinOpened;
            _player.Transport.TransportPatterns.NewSkinOpened -= NewTransportSkinOpened;
        }

        // PORTED_RVA: 0x584a9c4
        public void Dispose()
        {
            Detach();
        }
    }
}
