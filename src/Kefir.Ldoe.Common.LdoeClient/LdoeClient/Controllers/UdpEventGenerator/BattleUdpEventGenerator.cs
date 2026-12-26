// PORTED_CLASS: LdoeClient.Controllers.UdpEventGenerator.BattleUdpEventGenerator
using Framework.Legacy.Core.Value;
using LdoeClient.Models;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.RequestParsers;
using LdoeClient.Network;
using Models.Model.ClientParserDescription;

namespace LdoeClient.Controllers.UdpEventGenerator
{
    public class BattleUdpEventGenerator : UdpEventGenerator
    {
        private readonly IUdpWrapper _udpWrapper;
        private readonly ISyncModels _models;
        private readonly IChatsModelRequestParser _chatsModelRequestParser;
        private readonly bool _binaryRepresentation;
        private readonly IClientParserDescription _clientParser;

        // PORTED_RVA: 0x8a74624
        // PORTED_RVA: 0x8a746c0
        public event BattleUdpEventGeneratorHandler RequestReceived;

        // PORTED_RVA: 0x8a7475c
        public BattleUdpEventGenerator(IUdpWrapper udpWrapper, ISyncModels models, IClientParserDescription clientParserDescription, IChatsModelRequestParser chatsModelRequestParser, bool binaryRepresentation)
            : base(udpWrapper)
        {
            _udpWrapper = udpWrapper;
            _models = models;
            _chatsModelRequestParser = chatsModelRequestParser;
            _clientParser = clientParserDescription;
            _binaryRepresentation = binaryRepresentation;
        }

        // PORTED_RVA: 0x8a74820
        protected override void RequestHandle(IValue value)
        {
            switch (value[0].AsString())
            {
                case "init":
                    ReceiveInit(value);
                    break;
                case "update":
                    ReceiveUpdate(value);
                    break;
                case "afk":
                    _models.BattleModel.SetAfkBattleClosed();
                    break;
                case "apartment_permissions":
                    _models.BattleModel.SetApartmentPermissionsCloseReason();
                    break;
                case "apartment_grade_process":
                    _models.BattleModel.SetApartmentGradeProcessCloseReason();
                    break;
                case "delayed_leave":
                    _models.BattleModel.SetDelayedLeaveCloseReason();
                    break;
                case "timeout_closed":
                    _models.BattleModel.SetTimeoutCloseReason();
                    break;
                case "clan_delete_closing":
                    _models.BattleModel.SetClanBattleClosed();
                    break;
                case "pvp_chest_opened":
                    _models.SyncBattleModels.PvpChestSetOpenModel.SetOpenEntityIndex(value[1].AsInt());
                    break;
                case "delayed_response":
                    _models.BattleDelayedResponseModel.Response(value[1].AsLong(), new DelayedResponseValue(value[2].AsBool(), value[3]));
                    break;
            }
            CallRequestReceived(value);
        }

        // PORTED_RVA: 0x8a755e8
        private void ReceiveInit(IValue value)
        {
            long serverTime = _clientParser.BattleTsPath.Extract(value).AsLong();
            IValue from = _clientParser.BattleFromPath.Extract(value);
            IValue update = _clientParser.BattleUpdatePath.Extract(value);
            IValue removed = _clientParser.BattleRemovedPath.Extract(value);
            IValue chat = _clientParser.BattleChatPath.Extract(value);
            IValue worldEntityValue = _clientParser.BattleWorldEntityPath.Extract(value);
            IValue worldFrom = _clientParser.BattleWorldFromPath.Extract(value);
            IValue worldUpdate = _clientParser.BattleWorldUpdatePath.Extract(value);
            IValue worldRemoved = _clientParser.BattleWorldRemovedPath.Extract(value);
            _models.NavGridModel.Clear();
            _models.BattleEntities.InitData(serverTime, from, update, removed, worldEntityValue, worldFrom, worldUpdate, worldRemoved, _binaryRepresentation);
            _models.NavGridModel.Init();
            _models.InputSender.Reset();
            _models.BattleEntities.BattleReconciliation.Clear();
            IPlayerEntityModel player = _models.EntitiesModel.PlayerContainer.Server<IPlayerEntityModel>();
            _models.InputSender.SetInputIndex(player.InputIndex);
            _models.InputSender.Start();
            _models.ChatsModel.SetPlayerModel(player);
            _chatsModelRequestParser.UpdateLocalChat(serverTime, chat);
            _models.BattleModel.Init();
            _models.EntitiesModel.AfterUpdate();
        }

        // PORTED_RVA: 0x8a7698c
        private void ReceiveUpdate(IValue value)
        {
            long serverTime = _clientParser.BattleTsPath.Extract(value).AsLong();
            IValue from = _clientParser.BattleFromPath.Extract(value);
            IValue update = _clientParser.BattleUpdatePath.Extract(value);
            IValue removed = _clientParser.BattleRemovedPath.Extract(value);
            IValue chat = _clientParser.BattleChatPath.Extract(value);
            IValue worldEntityValue = _clientParser.BattleWorldEntityPath.Extract(value);
            IValue worldFrom = _clientParser.BattleWorldFromPath.Extract(value);
            IValue worldUpdate = _clientParser.BattleWorldUpdatePath.Extract(value);
            IValue worldRemoved = _clientParser.BattleWorldRemovedPath.Extract(value);
            _models.BattleEntities.UpdateData(serverTime, from, update, removed, worldEntityValue, worldFrom, worldUpdate, worldRemoved, _binaryRepresentation);
            _chatsModelRequestParser.UpdateLocalChat(serverTime, chat);
            _models.EntitiesModel.AfterUpdate();
        }

        // PORTED_RVA: 0x8a7748c
        protected override void DisconnectHandle()
        {
            _models.BattleModel.Disconnect();
            _models.BattleEntities.ClearTimeline();
            _models.InputSender.Stop();
            CallRequestReceived(new NullValue());
        }

        // PORTED_RVA: 0x8a777b0
        protected override void CloseHandle(string reason)
        {
            _models.InputSender.Stop();
            CallRequestReceived(new NullValue());
        }

        // PORTED_RVA: 0x8a77470
        private void CallRequestReceived(IValue value)
        {
            RequestReceived?.Invoke(value);
        }
    }
}
