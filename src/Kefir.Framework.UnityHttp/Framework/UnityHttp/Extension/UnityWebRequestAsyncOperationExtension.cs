// PORTED_CLASS: Framework.UnityHttp.Extension.UnityWebRequestAsyncOperationExtension
using Framework.Async.Awaiter;
using UnityEngine;
using UnityEngine.Networking;

namespace Framework.UnityHttp.Extension
{
    public static class UnityWebRequestAsyncOperationExtension
    {
        // PORTED_RVA: 0x8920624
        public static IAwaiter<UnityWebRequest.Result> GetAwaiter(this UnityWebRequestAsyncOperation operation)
        {
            var awaiter = new Awaiter<UnityWebRequest.Result>();
            if (operation.isDone)
            {
                awaiter.Complete(operation.webRequest.result);
            }
            else
            {
                operation.completed += OnComplete;
            }

            return awaiter;

            // PORTED_RVA: 0x89208ec
            void OnComplete(AsyncOperation _)
            {
                operation.completed -= OnComplete;
                awaiter.Complete(operation.webRequest.result);
            }
        }
    }
}
