// PORTED_CLASS: LocalPackages.Producer.Common.Descriptions.ProducerBlackboardDeclaration
namespace LocalPackages.Producer.Common.Descriptions
{
    public sealed class ProducerBlackboardDeclaration
    {
        // PORTED_RVA: 0x5f21300
        public string Guid { get; }

        // PORTED_RVA: 0x5f21308
        public string Key { get; }

        // PORTED_RVA: 0x5f21310
        public string Type { get; }

        // PORTED_RVA: 0x5f21318
        public ProducerBlackboardDeclaration(string guid, string key, string type)
        {
            Guid = guid;
            Key = key;
            Type = type == "boundslist" ? "bounds_list" : type;
        }
    }
}
