// PORTED_CLASS: Framework.Http.Dto.Response.OpsTokenResponse
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Response
{
    public class OpsTokenResponse : IEquatable<OpsTokenResponse>
    {
        // PORTED_RVA: 0x88b5a2c
        protected virtual Type EqualityContract => typeof(OpsTokenResponse);

        // PORTED_RVA: 0x88b5a8c
        // PORTED_RVA: 0x88b5a94
        [JsonPropertyName("token")]
        [JsonRequired]
        public string Token { get; set; }

        // PORTED_RVA: 0x88b5a0c
        public OpsTokenResponse(string Token)
        {
            this.Token = Token;
        }

        // PORTED_RVA: 0x88b5a9c
        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("OpsTokenResponse");
            stringBuilder.Append(" { ");
            if (PrintMembers(stringBuilder))
            {
                stringBuilder.Append(' ');
            }
            stringBuilder.Append('}');
            return stringBuilder.ToString();
        }

        // PORTED_RVA: 0x88b5b84
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            RuntimeHelpers.EnsureSufficientExecutionStack();
            builder.Append("Token = ");
            builder.Append(Token);
            return true;
        }

        // PORTED_RVA: 0x88b5bfc
        public override int GetHashCode()
        {
            return EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Token);
        }

        // PORTED_RVA: 0x88b5cb8
        public override bool Equals(object obj)
        {
            return Equals(obj as OpsTokenResponse);
        }

        // PORTED_RVA: 0x88b5d40
        public virtual bool Equals(OpsTokenResponse other)
        {
            if ((object)this != other)
            {
                if ((object)other != null && EqualityContract == other.EqualityContract)
                {
                    return EqualityComparer<string>.Default.Equals(Token, other.Token);
                }
                return false;
            }
            return true;
        }
    }
}
