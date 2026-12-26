// PORTED_CLASS: Assets.Core.Manager.DeepLinkRecord
namespace Assets.Core.Manager
{
    public class DeepLinkRecord
    {
        // PORTED_RVA: 0x578d3e4
        // PORTED_RVA: 0x578d3ec
        public string Id { get; private set; }

        // PORTED_RVA: 0x578d3f4
        // PORTED_RVA: 0x578d3fc
        public bool Commited { get; private set; }

        // PORTED_RVA: 0x578ceb8
        public DeepLinkRecord(string id, bool commited = false)
        {
            Id = id;
            Commited = commited;
        }

        // PORTED_RVA: 0x578d404
        public void Commit()
        {
            Commited = true;
        }
    }
}
