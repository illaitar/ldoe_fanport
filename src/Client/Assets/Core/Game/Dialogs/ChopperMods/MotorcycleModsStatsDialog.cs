// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.MotorcycleModsStatsDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Content;
using Assets.Core.Models.Transport;
using Extensions;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class MotorcycleModsStatsDialog : ModalDialogController
    {
        public StatsPanelController StatsController;

        // PORTED_RVA: 0x5271234
        protected override void OnShow()
        {
            base.OnShow();
            string transportId = GetParam("transport_id", "motorcycle");
            ContentView contentView = _manager.References.ContentViews["transport_mods"];
            TransportStatsViewDescription viewDescription = new TransportStatsViewDescription("stats", contentView.ParamsNode.GetNode(transportId));
            StatsController.Init(viewDescription, _manager.Player, _manager.Player.Transport.TryGet<TransportModel>(transportId));
        }

        // PORTED_RVA: 0x527176c
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x527177c
        protected override void OnHide()
        {
            base.OnHide();
            StatsController.Dispose();
        }

        // PORTED_RVA: 0x52717a8
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x527183c
        public MotorcycleModsStatsDialog()
        {
        }
    }
}
