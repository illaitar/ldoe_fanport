// PORTED_CLASS: Framework.Http.Dto.Request.Credentials
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Request
{
    public class Credentials : IEquatable<Credentials>
    {
        // PORTED_RVA: 0x88b5e4c
        protected virtual Type EqualityContract => typeof(Credentials);

        // PORTED_RVA: 0x88b5eac
        // PORTED_RVA: 0x88b5eb4
        [JsonPropertyName("jwt")]
        [JsonRequired]
        public string Jwt { get; set; }

        // PORTED_RVA: 0x88b5e2c
        public Credentials(string Jwt)
        {
            this.Jwt = Jwt;
        }

        // PORTED_RVA: 0x88b5ebc
        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("Credentials");
            stringBuilder.Append(" { ");
            if (PrintMembers(stringBuilder))
            {
                stringBuilder.Append(' ');
            }
            stringBuilder.Append('}');
            return stringBuilder.ToString();
        }

        // PORTED_RVA: 0x88b5fa4
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            RuntimeHelpers.EnsureSufficientExecutionStack();
            builder.Append("Jwt = ");
            builder.Append(Jwt);
            return true;
        }

        // PORTED_RVA: 0x88b601c
        public override int GetHashCode()
        {
            return EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Jwt);
        }

        // PORTED_RVA: 0x88b60d8
        public override bool Equals(object obj)
        {
            return Equals(obj as Credentials);
        }

        // PORTED_RVA: 0x88b6160
        public virtual bool Equals(Credentials other)
        {
            if ((object)this != other)
            {
                if ((object)other != null && EqualityContract == other.EqualityContract)
                {
                    return EqualityComparer<string>.Default.Equals(Jwt, other.Jwt);
                }
                return false;
            }
            return true;
        }
    }
}
