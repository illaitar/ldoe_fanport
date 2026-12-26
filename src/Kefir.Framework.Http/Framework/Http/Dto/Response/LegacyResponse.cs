// PORTED_CLASS: Framework.Http.Dto.Response.LegacyResponse
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Response
{
    public class LegacyResponse : IEquatable<LegacyResponse>
    {
        // PORTED_RVA: 0x88b4ccc
        protected virtual Type EqualityContract => typeof(LegacyResponse);

        // PORTED_RVA: 0x88b4d2c
        // PORTED_RVA: 0x88b4d34
        [JsonPropertyName("auth_token")]
        [JsonRequired]
        public string AuthToken { get; set; }

        // PORTED_RVA: 0x88b4cac
        public LegacyResponse(string AuthToken)
        {
            this.AuthToken = AuthToken;
        }

        // PORTED_RVA: 0x88b4d3c
        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("LegacyResponse");
            stringBuilder.Append(" { ");
            if (PrintMembers(stringBuilder))
            {
                stringBuilder.Append(' ');
            }
            stringBuilder.Append('}');
            return stringBuilder.ToString();
        }

        // PORTED_RVA: 0x88b4e24
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            RuntimeHelpers.EnsureSufficientExecutionStack();
            builder.Append("AuthToken = ");
            builder.Append(AuthToken);
            return true;
        }

        // PORTED_RVA: 0x88b4e9c
        public override int GetHashCode()
        {
            return EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(AuthToken);
        }

        // PORTED_RVA: 0x88b4f58
        public override bool Equals(object obj)
        {
            return Equals(obj as LegacyResponse);
        }

        // PORTED_RVA: 0x88b4fe0
        public virtual bool Equals(LegacyResponse other)
        {
            if ((object)this != other)
            {
                if ((object)other != null && EqualityContract == other.EqualityContract)
                {
                    return EqualityComparer<string>.Default.Equals(AuthToken, other.AuthToken);
                }
                return false;
            }
            return true;
        }
    }
}
