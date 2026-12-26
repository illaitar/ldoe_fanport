using System.Collections.Generic;
using Assets.Core.Manager.Requests;
using Framework.Legacy.Core.Either;

namespace Assets.Core.Manager.BtlConnectManager
{
    public class ClientSyncVersionRequest
    {
        public enum StageEnum
        {
            None = 0,
            Ready = 1,
            InProcess = 2,
            Complete = 3,
            Cancelled = 4,
        }

        private readonly RequestManager _requestManager;
        private readonly string _versionSync;
        private readonly Dictionary<string, string> _requestParameters;

        public IEither<string, string> Result { get; private set; }
        public StageEnum Stage { get; private set; }

        public ClientSyncVersionRequest(RequestManager requestManager, string versionSync)
        {
            _requestManager = requestManager;
            _versionSync = versionSync;
            _requestParameters = new Dictionary<string, string>
            {
                { "version", _versionSync }
            };
            Stage = StageEnum.Ready;
        }

        public async void Start()
        {
            Stage = StageEnum.InProcess;
            Result = new Left<string, string>("in_process");
            int attempts = 0;
            while (true)
            {
                Request request = await _requestManager.SendSocketRequest("send_client_sync_version", _requestParameters, null, null);
                if (Stage == StageEnum.Cancelled)
                {
                    return;
                }
                string error = request.GetResult().GetError();
                if (string.IsNullOrEmpty(error))
                {
                    Result = new Right<string, string>(string.Empty);
                    break;
                }
                Result = new Left<string, string>("[ClientSyncVersionRequest] Send client sync version error: " + error);
                attempts++;
                if (attempts >= 10)
                {
                    break;
                }
            }
            Stage = StageEnum.Complete;
        }

        public void Cancel()
        {
            Stage = StageEnum.Cancelled;
            Result = new Left<string, string>("cancelled");
        }
    }
}
