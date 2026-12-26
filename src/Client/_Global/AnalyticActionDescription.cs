// PORTED_CLASS: AnalyticActionDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;

public class AnalyticActionDescription : global::Assets.Core.Models.Description.Description
{
    // PORTED_RVA: 0x44c90e0
    // PORTED_RVA: 0x44c90e8
    public bool Once { get; private set; }

    // PORTED_RVA: 0x44c90f0
    // PORTED_RVA: 0x44c90f8
    public string ActionId { get; private set; }

    // PORTED_RVA: 0x44c9100
    public AnalyticActionDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
        : base(id, descrNode)
    {
        Once = descrNode.GetBool("once", true);
        ActionId = descrNode.GetString("action_id", string.Empty);
    }
}
