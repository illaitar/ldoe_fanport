// PORTED_CLASS: Client.Game.Features.WeaponWardrobe.WeaponWardrobeNotifiesController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Client.Game.Features.WeaponWardrobe
{
    public sealed class WeaponWardrobeNotifiesController : global::Assets.Core.Any.BaseCoreController
    {
        private readonly global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeNotifiesContainer _container;

        // PORTED_RVA: 0x5117e94
        public WeaponWardrobeNotifiesController(global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeNotifiesContainer container)
        {
            _container = container;
            _container.StopAnimation();
        }

        // PORTED_RVA: 0x511b7fc
        protected override void OnActivate()
        {
        }

        // PORTED_RVA: 0x511b800
        protected override void OnDeactivate()
        {
            _container.StopAnimation();
        }

        // PORTED_RVA: 0x511a6d0
        public void Notify(string term)
        {
            _container.ShowLabelNotify(term);
        }
    }
}
