// PORTED_CLASS: Models.Resources.ExperienceResourceDescription
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Ecs.Resource;

namespace Models.Resources
{
    public class ExperienceResourceDescription : ResourceDescription
    {
        // PORTED_RVA: 0x8af5118
        public IReadOnlyCollection<ExperienceLevelDescription> Levels { get; }

        // PORTED_RVA: 0x8af5120
        public int StartMaximum { get; }

        // PORTED_RVA: 0x8ada41c
        public ExperienceResourceDescription(IDescriptionReader reader)
            : base(reader.Id, reader.GetNode("type").AsString())
        {
            Levels = reader.GetNode("levels").BuildArray<ExperienceLevelDescription>();
            StartMaximum = reader.GetNode("start_maximum").AsInt();
        }
    }
}
