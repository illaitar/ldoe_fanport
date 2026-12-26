// PORTED_CLASS: Framework.Legacy.Ecs.Strategy.DefinitionExtensions
using System;

namespace Framework.Legacy.Ecs.Strategy
{
    public static class DefinitionExtensions
    {
        // PORTED_RVA: 0x88f62bc
        public static Definition FromString(string definition)
        {
            switch (definition)
            {
                case "database":
                    return Definition.Database;
                case "client":
                    return Definition.Client;
                case "room":
                    return Definition.Room;
                case "public":
                    return Definition.Public;
                case "member":
                    return Definition.Member;
                case "all":
                case null:
                    return Definition.All;
                case "full":
                    return Definition.Full;
                default:
                    throw new ArgumentException("Definition " + definition + " is not recognized in DefinitionExtensions.FromString()");
            }
        }
    }
}
