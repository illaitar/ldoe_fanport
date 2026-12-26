// PORTED_CLASS: Framework.Legacy.Utility.PathGenerator.IPathGenerator
// PORTED_CLASS: Framework.Legacy.Utility.PathGenerator.PathGenerator
// PORTED_CLASS: Framework.Legacy.Utility.PathGenerator.RegularPathGenerator
namespace Framework.Legacy.Utility.PathGenerator
{
    public interface IPathGenerator
    {
        string Generate();
    }

    public abstract class PathGenerator : IPathGenerator
    {
        // PORTED_RVA: 0x891bb0c
        protected PathGenerator()
        {
        }

        public abstract string Generate();
    }

    public class RegularPathGenerator : PathGenerator
    {
        private readonly string _path;

        // PORTED_RVA: 0x891bb14
        public RegularPathGenerator(string path)
        {
            _path = path;
        }

        // PORTED_RVA: 0x891bb44
        public override string Generate()
        {
            return _path;
        }
    }
}
