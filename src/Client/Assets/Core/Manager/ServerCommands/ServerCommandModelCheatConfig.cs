// PORTED_CLASS: Assets.Core.Manager.ServerCommands.ServerCommandModelCheatConfig
namespace Assets.Core.Manager.ServerCommands
{
    // PORTED_RVA: 0x57f311c
    // PORTED_RVA: 0x57f318c
    // PORTED_RVA: 0x57f3274
    // PORTED_RVA: 0x57f3324
    // PORTED_RVA: 0x57f3360
    // PORTED_RVA: 0x57f3380
    // PORTED_RVA: 0x57f343c
    // PORTED_RVA: 0x57f34c4
    // PORTED_RVA: 0x57f35b0
    // PORTED_RVA: 0x57f3618
    public record ServerCommandModelCheatConfig
    {
        // PORTED_RVA: 0x57f317c
        // PORTED_RVA: 0x57f3184
        public bool FailAllNewCommands { get; set; }

        // PORTED_RVA: 0x57f1654
        public ServerCommandModelCheatConfig(bool FailAllNewCommands)
        {
            this.FailAllNewCommands = FailAllNewCommands;
        }

        // PORTED_RVA: 0x57f364c
        public void Deconstruct(out bool FailAllNewCommands)
        {
            FailAllNewCommands = this.FailAllNewCommands;
        }
    }
}
