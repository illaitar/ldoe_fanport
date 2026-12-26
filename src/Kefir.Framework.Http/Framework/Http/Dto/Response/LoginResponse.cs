// PORTED_CLASS: Framework.Http.Dto.Response.LoginResponse
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Response
{
    public class LoginResponse : IEquatable<LoginResponse>
    {
        // PORTED_RVA: 0x88b551c
        protected virtual Type EqualityContract => typeof(LoginResponse);

        // PORTED_RVA: 0x88b557c
        // PORTED_RVA: 0x88b5584
        [JsonPropertyName("auth_token")]
        [JsonRequired]
        public string AuthToken { get; set; }

        // PORTED_RVA: 0x88b558c
        // PORTED_RVA: 0x88b5594
        [JsonPropertyName("new_user")]
        [JsonRequired]
        public bool NewUser { get; set; }

        // PORTED_RVA: 0x88b54ec
        public LoginResponse(string AuthToken, bool NewUser)
        {
            this.AuthToken = AuthToken;
            this.NewUser = NewUser;
        }

        // PORTED_RVA: 0x88b559c
        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("LoginResponse");
            stringBuilder.Append(" { ");
            if (PrintMembers(stringBuilder))
            {
                stringBuilder.Append(' ');
            }
            stringBuilder.Append('}');
            return stringBuilder.ToString();
        }

        // PORTED_RVA: 0x88b5684
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            RuntimeHelpers.EnsureSufficientExecutionStack();
            builder.Append("AuthToken = ");
            builder.Append(AuthToken);
            builder.Append(", NewUser = ");
            builder.Append(NewUser.ToString());
            return true;
        }

        // PORTED_RVA: 0x88b5768
        public override int GetHashCode()
        {
            return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(AuthToken)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(NewUser);
        }

        // PORTED_RVA: 0x88b5860
        public override bool Equals(object obj)
        {
            return Equals(obj as LoginResponse);
        }

        // PORTED_RVA: 0x88b58e8
        public virtual bool Equals(LoginResponse other)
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
