// PORTED_CLASS: __JobReflectionRegistrationOutput__8717809660274358183
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

internal class __JobReflectionRegistrationOutput__8717809660274358183
{
    // PORTED_RVA: 0x534f204
    public static void CreateJobReflectionData()
    {
        global::Unity.Jobs.IJobExtensions.EarlyJobInit<global::PreprocessMapJob>();
        global::System.Reflection.MethodInfo earlyJobInit = typeof(global::Unity.Jobs.IJobParallelForExtensions).GetMethod("EarlyJobInit", global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.Static);
        if (earlyJobInit != null)
        {
            global::System.Type chunksType = typeof(global::Terrain.InfiniteTerrainChunks);
            string[] nestedJobs = { "JobGenerateChunkMesh", "RemapJob", "RemapFinalizeJob" };
            for (int i = 0; i < nestedJobs.Length; i++)
            {
                global::System.Type jobType = chunksType.GetNestedType(nestedJobs[i], global::System.Reflection.BindingFlags.NonPublic);
                if (jobType != null)
                {
                    earlyJobInit.MakeGenericMethod(jobType).Invoke(null, null);
                }
            }
        }
        global::Unity.Jobs.IJobParallelForExtensions.EarlyJobInit<global::Location.GeneratorController.SwampGeneratorController.GaussianBlurJob>();
        global::Unity.Jobs.IJobParallelForExtensions.EarlyJobInit<global::Location.GeneratorController.SwampGeneratorController.SoftExpansionJob>();
        global::Unity.Jobs.IJobForExtensions.EarlyJobInit<global::Assets.Core.Game.Battle.Location.MeshColliderGenerator.GenerateColliderJob>();
    }

    // PORTED_RVA: 0x534f38c
    [global::UnityEngine.RuntimeInitializeOnLoadMethodAttribute(global::UnityEngine.RuntimeInitializeLoadType.AfterAssembliesLoaded)]
    public static void EarlyInit()
    {
        CreateJobReflectionData();
    }
}
