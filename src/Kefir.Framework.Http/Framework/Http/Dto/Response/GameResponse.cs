// PORTED_CLASS: Framework.Http.Dto.Response.GameResponse
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Response
{
    public class GameResponse : IEquatable<GameResponse>
    {
        // PORTED_RVA: 0x88b4184
        protected virtual Type EqualityContract => typeof(GameResponse);

        // PORTED_RVA: 0x88b41e4
        // PORTED_RVA: 0x88b41ec
        [JsonPropertyName("uid")]
        [JsonRequired]
        public string Uid { get; set; }

        // PORTED_RVA: 0x88b41f4
        // PORTED_RVA: 0x88b41fc
        [JsonPropertyName("token")]
        [JsonRequired]
        public string Token { get; set; }

        // PORTED_RVA: 0x88b4204
        // PORTED_RVA: 0x88b420c
        [JsonPropertyName("host")]
        [JsonRequired]
        public string Host { get; set; }

        // PORTED_RVA: 0x88b4214
        // PORTED_RVA: 0x88b421c
        [JsonPropertyName("port")]
        [JsonRequired]
        public ushort Port { get; set; }

        // PORTED_RVA: 0x88b4124
        public GameResponse(string Uid, string Token, string Host, ushort Port)
        {
            this.Uid = Uid;
            this.Token = Token;
            this.Host = Host;
            this.Port = Port;
        }

        // PORTED_RVA: 0x88b4224
        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("GameResponse");
            stringBuilder.Append(" { ");
            if (PrintMembers(stringBuilder))
            {
                stringBuilder.Append(' ');
            }
            stringBuilder.Append('}');
            return stringBuilder.ToString();
        }

        // PORTED_RVA: 0x88b430c
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            RuntimeHelpers.EnsureSufficientExecutionStack();
            builder.Append("Uid = ");
            builder.Append(Uid);
            builder.Append(", Token = ");
            builder.Append(Token);
            builder.Append(", Host = ");
            builder.Append(Host);
            builder.Append(", Port = ");
            builder.Append(Port.ToString());
            return true;
        }

        // PORTED_RVA: 0x88b4448
        public override int GetHashCode()
        {
            return (((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Uid)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Token)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Host)) * -1521134295 + EqualityComparer<ushort>.Default.GetHashCode(Port);
        }

        // PORTED_RVA: 0x88b4598
        public override bool Equals(object obj)
        {
            return Equals(obj as GameResponse);
        }

        // PORTED_RVA: 0x88b4620
        public virtual bool Equals(GameResponse other)
        {
            if ((object)this != other)
            {
                if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(Uid, other.Uid) && EqualityComparer<string>.Default.Equals(Token, other.Token) && EqualityComparer<string>.Default.Equals(Host, other.Host))
                {
                    return EqualityComparer<ushort>.Default.Equals(Port, other.Port);
                }
                return false;
            }
            return true;
        }
    }
}
