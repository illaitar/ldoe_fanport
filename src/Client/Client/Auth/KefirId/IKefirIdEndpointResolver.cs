// PORTED_CLASS: Client.Auth.KefirId.IKefirIdEndpointResolver
namespace Client.Auth.KefirId
{
    public interface IKefirIdEndpointResolver
    {
        global::Framework.Async.Awaiter.IAwaiter<global::Client.Auth.KefirId.KefirIdEndpoint> Resolve();
    }
}
