// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationsRequirements.BasePathMigrationRequirement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations.MigrationsRequirements
{
    public abstract class BasePathMigrationRequirement : MigrationRequirement
    {
        protected readonly string _rawPath;
        private readonly MigrationPathSegment[] _path;
        private readonly MigrationPathVisitor _evaluateAtLeaf;

        // PORTED_RVA: 0x604814c
        protected BasePathMigrationRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _rawPath = descrNode.GetString("path", "");
            _path = MigrationPathParser.ParsePath(_rawPath);
            _evaluateAtLeaf = EvaluateAtLeaf;
        }

        // PORTED_RVA: 0x6048254
        protected override bool OnCheck(MigrationContext context, IDictionary<string, object> node)
        {
            return MigrationPathWalker.Walk(node, _path, _evaluateAtLeaf, false);
        }

        // PORTED_RVA: 0x604826c
        private bool EvaluateAtLeaf(IDictionary<string, object> parent, string leafKey)
        {
            if (!parent.TryGetValue(leafKey, out object rawValue))
            {
                return false;
            }
            return Evaluate(rawValue);
        }

        protected abstract bool Evaluate(object rawValue);
    }
}
