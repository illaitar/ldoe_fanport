// PORTED_CLASS: Framework.Http.HttpTransport.IHttpTransport
using System;
using System.Net.Http;
using Framework.Async.Awaiter;
using Framework.Core.Either;

namespace Framework.Http.HttpTransport
{
    public interface IHttpTransport
    {
        IAwaiter<IEither<string, HttpResponse>> Send(HttpMethod method, Uri uri);
        IAwaiter<IEither<string, HttpResponse>> Send(HttpMethod method, Uri uri, (string, string)[] headers);
        IAwaiter<IEither<string, HttpResponse>> Send(HttpMethod method, Uri uri, (string, string)[] headers, byte[] content);
    }
}
