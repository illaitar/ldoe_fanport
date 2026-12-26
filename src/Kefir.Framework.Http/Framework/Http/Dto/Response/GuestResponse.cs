// PORTED_CLASS: Framework.Http.Dto.Response.GuestResponse
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Response
{
    public class GuestResponse : IEquatable<GuestResponse>
    {
        // PORTED_RVA: 0x88b47bc
        protected virtual Type EqualityContract => typeof(GuestResponse);

        // PORTED_RVA: 0x88b481c
        // PORTED_RVA: 0x88b4824
        [JsonPropertyName("auth_token")]
        [JsonRequired]
        public string AuthToken { get; set; }

        // PORTED_RVA: 0x88b482c
        // PORTED_RVA: 0x88b4834
        [JsonPropertyName("new_user")]
        [JsonRequired]
        public bool NewUser { get; set; }

        // PORTED_RVA: 0x88b478c
        public GuestResponse(string AuthToken, bool NewUser)
        {
            this.AuthToken = AuthToken;
            this.NewUser = NewUser;
        }

        // PORTED_RVA: 0x88b483c
        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("GuestResponse");
            stringBuilder.Append(" { ");
            if (PrintMembers(stringBuilder))
            {
                stringBuilder.Append(' ');
            }
            stringBuilder.Append('}');
            return stringBuilder.ToString();
        }

        // PORTED_RVA: 0x88b4924
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            RuntimeHelpers.EnsureSufficientExecutionStack();
            builder.Append("AuthToken = ");
            builder.Append(AuthToken);
            builder.Append(", NewUser = ");
            builder.Append(NewUser.ToString());
            return true;
        }

        // PORTED_RVA: 0x88b4a08
        public override int GetHashCode()
        {
            return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(AuthToken)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(NewUser);
        }

        // PORTED_RVA: 0x88b4b00
        public override bool Equals(object obj)
        {
            return Equals(obj as GuestResponse);
        }

        // PORTED_RVA: 0x88b4b88
        public virtual bool Equals(GuestResponse other)
        {
            if ((object)this != other)
            {
                if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<string>.Default.Equals(AuthToken, other.AuthToken))
                {
                    return EqualityComparer<bool>.Default.Equals(NewUser, other.NewUser);
                }
                return false;
            }
            return true;
        }
    }
}
