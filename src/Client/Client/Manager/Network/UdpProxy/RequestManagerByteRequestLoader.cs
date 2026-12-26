// PORTED_CLASS: Client.Manager.Network.UdpProxy.RequestManagerByteRequestLoader
using Assets.Core.Manager;
using Assets.Core.Manager.Requests;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;

namespace Client.Manager.Network.UdpProxy
{
    public class RequestManagerByteRequestLoader : IHttpByteRequestLoader
    {
        private readonly RequestManager _requestManager;

        // PORTED_RVA: 0x4d91f44
        public RequestManagerByteRequestLoader(RequestManager requestManager)
        {
            _requestManager = requestManager;
        }

        // PORTED_RVA: 0x4d91f74
        // PORTED_RVA: 0x4d9206c
        public async IAwaiter<IEither<string, byte[]>> SendGetBytesRequest(float time, string url)
        {
            GetByteRequest request = (GetByteRequest)await _requestManager.SendGetBytesRequest(time, url);
            string error = request.GetError();
            if (!string.IsNullOrEmpty(error))
            {
                return new Left<string, byte[]>(error);
            }

            return new Right<string, byte[]>(request.GetByteResponse());
        }
    }
}
