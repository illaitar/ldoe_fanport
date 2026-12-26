// PORTED_CLASS: Framework.UnityHttp.HttpTransport.UnityHttpTransport
using System;
using System.Net.Http;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Extension;
using Framework.Http.HttpTransport;
using Framework.UnityHttp.Extension;
using Framework.UnityHttp.HttpHeaders;
using UnityEngine.Networking;

namespace Framework.UnityHttp.HttpTransport
{
    public class UnityHttpTransport : IHttpTransport
    {
        private readonly TimeSpan _timeout;

        // PORTED_RVA: 0x891fde4
        public UnityHttpTransport(TimeSpan timeout)
        {
            _timeout = timeout;
        }

        // PORTED_RVA: 0x891fe0c
        public IAwaiter<IEither<string, HttpResponse>> Send(HttpMethod method, Uri uri)
        {
            var request = BuildRequest(method, uri);
            return Send(request);
        }

        // PORTED_RVA: 0x891ffb4
        public IAwaiter<IEither<string, HttpResponse>> Send(HttpMethod method, Uri uri, (string Key, string Value)[] headers)
        {
            var request = BuildRequest(method, uri);
            AddHeaders(request, headers);
            return Send(request);
        }

        // PORTED_RVA: 0x8920064
        public IAwaiter<IEither<string, HttpResponse>> Send(HttpMethod method, Uri uri, (string Key, string Value)[] headers, byte[] content)
        {
            var request = BuildRequest(method, uri);
            AddHeaders(request, headers);
            SetContent(request, content);
            return Send(request);
        }

        // PORTED_RVA: 0x891fe28
        private UnityWebRequest BuildRequest(HttpMethod method, Uri uri)
        {
            var request = new UnityWebRequest(uri, method.Method);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.timeout = (int)_timeout.TotalSeconds;
            return request;
        }

        // PORTED_RVA: 0x891ffec
        private void AddHeaders(UnityWebRequest request, (string Key, string Value)[] headers)
        {
            for (int i = 0; i < headers.Length; i++)
            {
                request.SetRequestHeader(headers[i].Key, headers[i].Value);
            }
        }

        // PORTED_RVA: 0x89200b4
        private void SetContent(UnityWebRequest request, byte[] content)
        {
            request.uploadHandler = new UploadHandlerRaw(content);
        }

        // PORTED_RVA: 0x891ff34
        private IAwaiter<IEither<string, HttpResponse>> Send(UnityWebRequest request)
        {
            var awaiter = new Awaiter<IEither<string, HttpResponse>>();
            SendAsync(request, awaiter);
            return awaiter;
        }

        // PORTED_RVA: 0x892012c
        // PORTED_RVA: 0x89201ec
        // PORTED_RVA: 0x89207d8
        private async void SendAsync(UnityWebRequest request, IDeferred<IEither<string, HttpResponse>> deferred)
        {
            await request.SendWebRequest();
            long responseCode = request.responseCode;
            if (responseCode < 1)
            {
                deferred.Left(request.error);
            }
            else
            {
                var data = request.downloadHandler.data;
                var headers = new UnityHttpHeaders(request.GetResponseHeaders());
                var response = new HttpResponse((int)responseCode, data, headers);
                deferred.Right(response);
            }

            request.Dispose();
        }
    }
}
