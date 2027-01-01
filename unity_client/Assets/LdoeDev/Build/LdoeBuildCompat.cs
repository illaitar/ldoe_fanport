using Ldoe.Dev.Build;

// Backwards-compatible batchmode entrypoints for existing scripts calling -executeMethod LdoeAddressablesBuilder.*
public static class LdoeAddressablesBuilder
{
    public static void SetupAddressables() => AddressablesCatalogSetup.SetupAddressables();
    public static void BuildAddressablesContent() => AddressablesCatalogSetup.BuildAddressablesContent(cleanFirst: true);
    public static void BuildMacOSPlayableApp() => MacBuildPipeline.BuildFullApp();
    public static void RebuildMacOSPlayerOnly() => MacBuildPipeline.RebuildPlayerOnly();
    public static void FixSdfFontAtlasesAndRebuild() => MacBuildPipeline.FixSdfFontAtlasesAndRebuild();
    public static void RebuildAddressablesAndPlayer() => MacBuildPipeline.RebuildAddressablesAndPlayer();
    public static void BuildiOSXcodeProject() => IosBuildPipeline.BuildAddressablesAndExportXcode();
    public static void BuildiOSAddressablesIncrementalAndExport() => IosBuildPipeline.BuildAddressablesIncrementalAndExportXcode();
    public static void ExportiOSXcodeProjectOnly() => IosBuildPipeline.ExportXcodeProjectOnly();
    public static void OptimizeUrpAssetsForMetal() => UrpMetalOptimizer.OptimizeUrpAssetsForMetal();
}
