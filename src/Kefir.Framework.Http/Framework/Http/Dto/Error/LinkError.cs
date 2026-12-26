// PORTED_CLASS: Framework.Http.Dto.Error.LinkError
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Error
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
    [JsonDerivedType(typeof(Database), "database")]
    [JsonDerivedType(typeof(Authorization), "authorization")]
    public abstract class LinkError : IEquatable<LinkError>
    {
        public sealed class Database : LinkError, IEquatable<Database>
        {
            // PORTED_RVA: 0x88b97d0
            protected override Type EqualityContract => typeof(Database);

            // PORTED_RVA: 0x88b9830
            // PORTED_RVA: 0x88b9838
            [JsonPropertyName("message")]
            [JsonRequired]
            public DatabaseMessage Message { get; set; }

            // PORTED_RVA: 0x88b97c0
            public Database(DatabaseMessage Message)
            {
                this.Message = Message;
            }

            // PORTED_RVA: 0x88b9840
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

            // PORTED_RVA: 0x88b9928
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

            // PORTED_RVA: 0x88b99e0
            public override int GetHashCode()
            {
                return base.GetHashCode() * -1521134295 + EqualityComparer<DatabaseMessage>.Default.GetHashCode(Message);
            }

            // PORTED_RVA: 0x88b9a5c
            public override bool Equals(object obj)
            {
                return Equals(obj as Database);
            }

            // PORTED_RVA: 0x88b9b58
            public sealed override bool Equals(LinkError other)
            {
                return Equals((object)other);
            }

            // PORTED_RVA: 0x88b9ac0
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

        public sealed class Authorization : LinkError, IEquatable<Authorization>
        {
            // PORTED_RVA: 0x88b9b74
            protected override Type EqualityContract => typeof(Authorization);

            // PORTED_RVA: 0x88b9bd4
            // PORTED_RVA: 0x88b9bdc
            [JsonPropertyName("message")]
            [JsonRequired]
            public AuthorizationMessage Message { get; set; }

            // PORTED_RVA: 0x88b9b64
            public Authorization(AuthorizationMessage Message)
            {
                this.Message = Message;
            }

            // PORTED_RVA: 0x88b9be4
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

            // PORTED_RVA: 0x88b9ccc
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

            // PORTED_RVA: 0x88b9d84
            public override int GetHashCode()
            {
                return base.GetHashCode() * -1521134295 + EqualityComparer<AuthorizationMessage>.Default.GetHashCode(Message);
            }

            // PORTED_RVA: 0x88b9e00
            public override bool Equals(object obj)
            {
                return Equals(obj as Authorization);
            }

            // PORTED_RVA: 0x88b9efc
            public sealed override bool Equals(LinkError other)
            {
                return Equals((object)other);
            }

            // PORTED_RVA: 0x88b9e64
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

        [JsonConverter(typeof(JsonStringEnumConverter<DatabaseMessage>))]
        public enum DatabaseMessage
        {
            UserNotFound = 0,
            Conflict = 1,
            Pool = 2,
            Other = 3,
        }

        [JsonConverter(typeof(JsonStringEnumConverter<AuthorizationMessage>))]
        public enum AuthorizationMessage
        {
            ValidationFailed = 0,
            RemoteRequestFailed = 1,
        }

        // PORTED_RVA: 0x88b94e4
        protected virtual Type EqualityContract => typeof(LinkError);

        // PORTED_RVA: 0x88b9544
        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("LinkError");
            stringBuilder.Append(" { ");
            if (PrintMembers(stringBuilder))
            {
                stringBuilder.Append(' ');
            }
            stringBuilder.Append('}');
            return stringBuilder.ToString();
        }

        // PORTED_RVA: 0x88b962c
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            return false;
        }

        // PORTED_RVA: 0x88b9634
        public override int GetHashCode()
        {
            return EqualityComparer<Type>.Default.GetHashCode(EqualityContract);
        }

        // PORTED_RVA: 0x88b96a8
        public override bool Equals(object obj)
        {
            return Equals(obj as LinkError);
        }

        // PORTED_RVA: 0x88b9730
        public virtual bool Equals(LinkError other)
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

        // PORTED_RVA: 0x88b97b8
        protected LinkError()
        {
        }
    }
}
