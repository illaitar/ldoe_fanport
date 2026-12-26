// PORTED_CLASS: Framework.Http.Dto.Error.LegacyError
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Error
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
    [JsonDerivedType(typeof(Database), "database")]
    [JsonDerivedType(typeof(LegacyAuth), "legacy_auth")]
    [JsonDerivedType(typeof(RepeatedMigration), "repeated_migration")]
    public abstract class LegacyError : IEquatable<LegacyError>
    {
        public sealed class Database : LegacyError, IEquatable<Database>
        {
            // PORTED_RVA: 0x88b8a08
            protected override Type EqualityContract => typeof(Database);

            // PORTED_RVA: 0x88b8a68
            // PORTED_RVA: 0x88b8a70
            [JsonPropertyName("message")]
            [JsonRequired]
            public DatabaseMessage Message { get; set; }

            // PORTED_RVA: 0x88b89f8
            public Database(DatabaseMessage Message)
            {
                this.Message = Message;
            }

            // PORTED_RVA: 0x88b8a78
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

            // PORTED_RVA: 0x88b8b60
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

            // PORTED_RVA: 0x88b8c18
            public override int GetHashCode()
            {
                return base.GetHashCode() * -1521134295 + EqualityComparer<DatabaseMessage>.Default.GetHashCode(Message);
            }

            // PORTED_RVA: 0x88b8c94
            public override bool Equals(object obj)
            {
                return Equals(obj as Database);
            }

            // PORTED_RVA: 0x88b8d90
            public sealed override bool Equals(LegacyError other)
            {
                return Equals((object)other);
            }

            // PORTED_RVA: 0x88b8cf8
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

        public sealed class LegacyAuth : LegacyError, IEquatable<LegacyAuth>
        {
            // PORTED_RVA: 0x88b8dac
            protected override Type EqualityContract => typeof(LegacyAuth);

            // PORTED_RVA: 0x88b8e0c
            // PORTED_RVA: 0x88b8e14
            [JsonPropertyName("message")]
            [JsonRequired]
            public LegacyAuthMessage Message { get; set; }

            // PORTED_RVA: 0x88b8d9c
            public LegacyAuth(LegacyAuthMessage Message)
            {
                this.Message = Message;
            }

            // PORTED_RVA: 0x88b8e1c
            public override string ToString()
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append("LegacyAuth");
                stringBuilder.Append(" { ");
                if (PrintMembers(stringBuilder))
                {
                    stringBuilder.Append(' ');
                }
                stringBuilder.Append('}');
                return stringBuilder.ToString();
            }

            // PORTED_RVA: 0x88b8f04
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

            // PORTED_RVA: 0x88b8fbc
            public override int GetHashCode()
            {
                return base.GetHashCode() * -1521134295 + EqualityComparer<LegacyAuthMessage>.Default.GetHashCode(Message);
            }

            // PORTED_RVA: 0x88b9038
            public override bool Equals(object obj)
            {
                return Equals(obj as LegacyAuth);
            }

            // PORTED_RVA: 0x88b9134
            public sealed override bool Equals(LegacyError other)
            {
                return Equals((object)other);
            }

            // PORTED_RVA: 0x88b909c
            public bool Equals(LegacyAuth other)
            {
                if ((object)this != other)
                {
                    if (base.Equals(other))
                    {
                        return EqualityComparer<LegacyAuthMessage>.Default.Equals(Message, other.Message);
                    }
                    return false;
                }
                return true;
            }
        }

        public sealed class RepeatedMigration : LegacyError, IEquatable<RepeatedMigration>
        {
            // PORTED_RVA: 0x88b9150
            protected override Type EqualityContract => typeof(RepeatedMigration);

            // PORTED_RVA: 0x88b91b0
            // PORTED_RVA: 0x88b91b8
            [JsonPropertyName("account")]
            [JsonRequired]
            public MigratedAccount Account { get; set; }

            // PORTED_RVA: 0x88b9140
            public RepeatedMigration(MigratedAccount Account)
            {
                this.Account = Account;
            }

            // PORTED_RVA: 0x88b91c0
            public override string ToString()
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append("RepeatedMigration");
                stringBuilder.Append(" { ");
                if (PrintMembers(stringBuilder))
                {
                    stringBuilder.Append(' ');
                }
                stringBuilder.Append('}');
                return stringBuilder.ToString();
            }

            // PORTED_RVA: 0x88b92a8
            protected override bool PrintMembers(StringBuilder builder)
            {
                if (base.PrintMembers(builder))
                {
                    builder.Append(", ");
                }
                builder.Append("Account = ");
                builder.Append(Account.ToString());
                return true;
            }

            // PORTED_RVA: 0x88b9360
            public override int GetHashCode()
            {
                return base.GetHashCode() * -1521134295 + EqualityComparer<MigratedAccount>.Default.GetHashCode(Account);
            }

            // PORTED_RVA: 0x88b93dc
            public override bool Equals(object obj)
            {
                return Equals(obj as RepeatedMigration);
            }

            // PORTED_RVA: 0x88b94d8
            public sealed override bool Equals(LegacyError other)
            {
                return Equals((object)other);
            }

            // PORTED_RVA: 0x88b9440
            public bool Equals(RepeatedMigration other)
            {
                if ((object)this != other)
                {
                    if (base.Equals(other))
                    {
                        return EqualityComparer<MigratedAccount>.Default.Equals(Account, other.Account);
                    }
                    return false;
                }
                return true;
            }
        }

        [JsonConverter(typeof(JsonStringEnumConverter<DatabaseMessage>))]
        public enum DatabaseMessage
        {
            Pool = 0,
            Other = 1,
        }

        [JsonConverter(typeof(JsonStringEnumConverter<LegacyAuthMessage>))]
        public enum LegacyAuthMessage
        {
            InvalidToken = 0,
            Disabled = 1,
        }

        [JsonConverter(typeof(JsonStringEnumConverter<MigratedAccount>))]
        public enum MigratedAccount
        {
            Guest = 0,
            Linked = 1,
            Deactivated = 2,
        }

        // PORTED_RVA: 0x88b871c
        protected virtual Type EqualityContract => typeof(LegacyError);

        // PORTED_RVA: 0x88b877c
        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("LegacyError");
            stringBuilder.Append(" { ");
            if (PrintMembers(stringBuilder))
            {
                stringBuilder.Append(' ');
            }
            stringBuilder.Append('}');
            return stringBuilder.ToString();
        }

        // PORTED_RVA: 0x88b8864
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            return false;
        }

        // PORTED_RVA: 0x88b886c
        public override int GetHashCode()
        {
            return EqualityComparer<Type>.Default.GetHashCode(EqualityContract);
        }

        // PORTED_RVA: 0x88b88e0
        public override bool Equals(object obj)
        {
            return Equals(obj as LegacyError);
        }

        // PORTED_RVA: 0x88b8968
        public virtual bool Equals(LegacyError other)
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

        // PORTED_RVA: 0x88b89f0
        protected LegacyError()
        {
        }
    }
}
