// PORTED_CLASS: Client.Manager.BigQuery.CompactException
namespace Client.Manager.BigQuery
{
    // PORTED_RVA: 0x4ea9d30
    // PORTED_RVA: 0x4ea9db0
    // PORTED_RVA: 0x4ea9e98
    // PORTED_RVA: 0x4ea9f44
    // PORTED_RVA: 0x4ea9f80
    // PORTED_RVA: 0x4ea9fa0
    // PORTED_RVA: 0x4eaa084
    // PORTED_RVA: 0x4eaa10c
    // PORTED_RVA: 0x4eaa21c
    // PORTED_RVA: 0x4eaa274
    public record CompactException
    {
        // PORTED_RVA: 0x4ea9d90
        // PORTED_RVA: 0x4ea9d98
        public string TargetSite { get; set; }

        // PORTED_RVA: 0x4ea9da0
        // PORTED_RVA: 0x4ea9da8
        public string Name { get; set; }

        // PORTED_RVA: 0x4ea9cf4
        public CompactException(string TargetSite, string Name)
        {
            this.TargetSite = TargetSite;
            this.Name = Name;
        }

        // PORTED_RVA: 0x4ea9cb8
        public void Deconstruct(out string TargetSite, out string Name)
        {
            TargetSite = this.TargetSite;
            Name = this.Name;
        }
    }
}
