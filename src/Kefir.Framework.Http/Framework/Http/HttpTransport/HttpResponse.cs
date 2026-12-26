// PORTED_CLASS: Framework.Http.HttpTransport.HttpResponse
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Http.HttpHeaders;

namespace Framework.Http.HttpTransport
{
    public class HttpResponse : IEquatable<HttpResponse>
    {
        // PORTED_RVA: 0x88b34e0
        protected virtual Type EqualityContract => typeof(HttpResponse);

        // PORTED_RVA: 0x88b3540
        public int StatusCode { get; }

        // PORTED_RVA: 0x88b3548
        public byte[] Data { get; }

        // PORTED_RVA: 0x88b3550
        public IHttpHeaders Headers { get; }

        // PORTED_RVA: 0x88b349c
        public HttpResponse(int StatusCode, byte[] Data, IHttpHeaders Headers)
        {
            this.StatusCode = StatusCode;
            this.Data = Data;
            this.Headers = Headers;
        }

        // PORTED_RVA: 0x88b3558
        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("HttpResponse");
            stringBuilder.Append(" { ");
            if (PrintMembers(stringBuilder))
            {
                stringBuilder.Append(' ');
            }
            stringBuilder.Append('}');
            return stringBuilder.ToString();
        }

        // PORTED_RVA: 0x88b3640
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            RuntimeHelpers.EnsureSufficientExecutionStack();
            builder.Append("StatusCode = ");
            builder.Append(StatusCode.ToString());
            builder.Append(", Data = ");
            builder.Append(Data);
            builder.Append(", Headers = ");
            builder.Append(Headers);
            return true;
        }

        // PORTED_RVA: 0x88b3740
        public override int GetHashCode()
        {
            return ((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(StatusCode)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(Data)) * -1521134295 + EqualityComparer<IHttpHeaders>.Default.GetHashCode(Headers);
        }

        // PORTED_RVA: 0x88b387c
        public override bool Equals(object obj)
        {
            return Equals(obj as HttpResponse);
        }

        // PORTED_RVA: 0x88b3904
        public virtual bool Equals(HttpResponse other)
        {
            if ((object)this != other)
            {
                if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<int>.Default.Equals(StatusCode, other.StatusCode) && EqualityComparer<byte[]>.Default.Equals(Data, other.Data))
                {
                    return EqualityComparer<IHttpHeaders>.Default.Equals(Headers, other.Headers);
                }
                return false;
            }
            return true;
        }
    }
}
