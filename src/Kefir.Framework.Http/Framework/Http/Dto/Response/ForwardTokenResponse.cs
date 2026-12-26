// PORTED_CLASS: Framework.Http.Dto.Response.ForwardTokenResponse
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Response
{
    public class ForwardTokenResponse : IEquatable<ForwardTokenResponse>
    {
        // PORTED_RVA: 0x88b3d24
        protected virtual Type EqualityContract => typeof(ForwardTokenResponse);

        // PORTED_RVA: 0x88b3d84
        // PORTED_RVA: 0x88b3d8c
        [JsonPropertyName("token")]
        [JsonRequired]
        public string Token { get; set; }

        // PORTED_RVA: 0x88b3d04
        public ForwardTokenResponse(string Token)
        {
            this.Token = Token;
        }

        // PORTED_RVA: 0x88b3d94
        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("ForwardTokenResponse");
            stringBuilder.Append(" { ");
            if (PrintMembers(stringBuilder))
            {
                stringBuilder.Append(' ');
            }
            stringBuilder.Append('}');
            return stringBuilder.ToString();
        }

        // PORTED_RVA: 0x88b3e7c
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            RuntimeHelpers.EnsureSufficientExecutionStack();
            builder.Append("Token = ");
            builder.Append(Token);
            return true;
        }

        // PORTED_RVA: 0x88b3ef4
        public override int GetHashCode()
        {
            return EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Token);
        }

        // PORTED_RVA: 0x88b3fb0
        public override bool Equals(object obj)
        {
            return Equals(obj as ForwardTokenResponse);
        }

        // PORTED_RVA: 0x88b4038
        public virtual bool Equals(ForwardTokenResponse other)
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
