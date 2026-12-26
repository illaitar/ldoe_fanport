// PORTED_CLASS: Framework.Http.Dto.Error.LoginError
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Error
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
    [JsonDerivedType(typeof(Database), "database")]
    [JsonDerivedType(typeof(Authorization), "authorization")]
    public abstract class LoginError : IEquatable<LoginError>
    {
        public sealed class Database : LoginError, IEquatable<Database>
        {
            // PORTED_RVA: 0x88ba1f4
            protected override Type EqualityContract => typeof(Database);

            // PORTED_RVA: 0x88ba254
            // PORTED_RVA: 0x88ba25c
            [JsonPropertyName("message")]
            [JsonRequired]
            public DatabaseMessage Message { get; set; }

            // PORTED_RVA: 0x88ba1e4
            public Database(DatabaseMessage Message)
            {
                this.Message = Message;
            }

            // PORTED_RVA: 0x88ba264
            public override string ToString()
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append("Database");
                stringBuilder.Append(" { ");
                if (PrintMembers(stringBuilder))
                {
                    stringBuilder.Append(' ');
                }
                stringBuilder.Append('}');
                return stringBuilder.ToString();
            }

            // PORTED_RVA: 0x88ba34c
            protected override bool PrintMembers(StringBuilder builder)
            {
                if (base.PrintMembers(builder))
                {
                    builder.Append(", ");
                }
                builder.Append("Message = ");
                builder.Append(Message.ToString());
                return true;
            }

            // PORTED_RVA: 0x88ba404
            public override int GetHashCode()
            {
                return base.GetHashCode() * -1521134295 + EqualityComparer<DatabaseMessage>.Default.GetHashCode(Message);
            }

            // PORTED_RVA: 0x88ba480
            public override bool Equals(object obj)
            {
                return Equals(obj as Database);
            }

            // PORTED_RVA: 0x88ba57c
            public sealed override bool Equals(LoginError other)
            {
                return Equals((object)other);
            }

            // PORTED_RVA: 0x88ba4e4
            public bool Equals(Database other)
            {
                if ((object)this != other)
                {
                    if (base.Equals(other))
                    {
                        return EqualityComparer<DatabaseMessage>.Default.Equals(Message, other.Message);
                    }
                    return false;
                }
                return true;
            }
        }

        public sealed class Authorization : LoginError, IEquatable<Authorization>
        {
            // PORTED_RVA: 0x88ba598
            protected override Type EqualityContract => typeof(Authorization);

            // PORTED_RVA: 0x88ba5f8
            // PORTED_RVA: 0x88ba600
            [JsonPropertyName("message")]
            [JsonRequired]
            public AuthorizationMessage Message { get; set; }

            // PORTED_RVA: 0x88ba588
            public Authorization(AuthorizationMessage Message)
            {
                this.Message = Message;
            }

            // PORTED_RVA: 0x88ba608
            public override string ToString()
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append("Authorization");
                stringBuilder.Append(" { ");
                if (PrintMembers(stringBuilder))
                {
                    stringBuilder.Append(' ');
                }
                stringBuilder.Append('}');
                return stringBuilder.ToString();
            }

            // PORTED_RVA: 0x88ba6f0
            protected override bool PrintMembers(StringBuilder builder)
            {
                if (base.PrintMembers(builder))
                {
                    builder.Append(", ");
                }
                builder.Append("Message = ");
                builder.Append(Message.ToString());
                return true;
            }

            // PORTED_RVA: 0x88ba7a8
            public override int GetHashCode()
            {
                return base.GetHashCode() * -1521134295 + EqualityComparer<AuthorizationMessage>.Default.GetHashCode(Message);
            }

            // PORTED_RVA: 0x88ba824
            public override bool Equals(object obj)
            {
                return Equals(obj as Authorization);
            }

            // PORTED_RVA: 0x88ba920
            public sealed override bool Equals(LoginError other)
            {
                return Equals((object)other);
            }

            // PORTED_RVA: 0x88ba888
            public bool Equals(Authorization other)
            {
                if ((object)this != other)
                {
                    if (base.Equals(other))
                    {
                        return EqualityComparer<AuthorizationMessage>.Default.Equals(Message, other.Message);
                    }
                    return false;
                }
                return true;
            }
        }

        [JsonConverter(typeof(JsonStringEnumConverter<AuthorizationMessage>))]
        public enum AuthorizationMessage
        {
            ValidationFailed = 0,
            RemoteRequestFailed = 1,
        }

        [JsonConverter(typeof(JsonStringEnumConverter<DatabaseMessage>))]
        public enum DatabaseMessage
        {
            Pool = 0,
            Other = 1,
        }

        // PORTED_RVA: 0x88b9f08
        protected virtual Type EqualityContract => typeof(LoginError);

        // PORTED_RVA: 0x88b9f68
        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("LoginError");
            stringBuilder.Append(" { ");
            if (PrintMembers(stringBuilder))
            {
                stringBuilder.Append(' ');
            }
            stringBuilder.Append('}');
            return stringBuilder.ToString();
        }

        // PORTED_RVA: 0x88ba050
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            return false;
        }

        // PORTED_RVA: 0x88ba058
        public override int GetHashCode()
        {
            return EqualityComparer<Type>.Default.GetHashCode(EqualityContract);
        }

        // PORTED_RVA: 0x88ba0cc
        public override bool Equals(object obj)
        {
            return Equals(obj as LoginError);
        }

        // PORTED_RVA: 0x88ba154
        public virtual bool Equals(LoginError other)
        {
            if ((object)this != other)
            {
                if ((object)other != null)
                {
                    return EqualityContract == other.EqualityContract;
                }
                return false;
            }
            return true;
        }

        // PORTED_RVA: 0x88ba1dc
        protected LoginError()
        {
        }
    }
}
