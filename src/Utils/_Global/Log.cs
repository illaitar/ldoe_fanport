// PORTED_CLASS: Log
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public static class Log
{
    // PORTED_RVA: 0x9e6c1a4
    [global::UnityEngine.RuntimeInitializeOnLoadMethodAttribute(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
    }

    // PORTED_RVA: 0x9e6c1a8
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void Configure(global::Utils.ClientOptions options)
    {
    }

    // PORTED_RVA: 0x9e6c1ac
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void Update()
    {
    }

    // PORTED_RVA: 0x9e6c1b0
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void SetDebug(bool value)
    {
    }

    // PORTED_RVA: 0x9e6c1b4
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void SetDebugWarning(bool value)
    {
    }

    // PORTED_RVA: 0x9e6c1b8
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void SetDebugError(bool value)
    {
    }

    // PORTED_RVA: 0x9e6c1bc
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void SetColored(bool value)
    {
    }

    // PORTED_RVA: 0x9e6c1c0
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void SetChannel(global::LdoeClient.Utils.LogChannel channel, bool enabled)
    {
    }

    // PORTED_RVA: 0x9e6c1c4
    public static bool IsChannelEnabled(global::LdoeClient.Utils.LogChannel channel)
    {
        return false;
    }

    // PORTED_RVA: 0x9e6c1cc
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void Info(object message)
    {
    }

    // PORTED_RVA: 0x9e6c1d0
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void Info(global::LdoeClient.Utils.LogChannel channel, object message)
    {
    }

    // PORTED_RVA: 0x9e6c1d4
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void Info(object message, global::UnityEngine.Object context)
    {
    }

    // PORTED_RVA: 0x9e6c1d8
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void Format(string format, params object[] args)
    {
    }

    // PORTED_RVA: 0x9e6c1dc
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void Format(global::LdoeClient.Utils.LogChannel channel, string format, params object[] args)
    {
    }

    // PORTED_RVA: 0x9e6c1e0
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void Format(global::UnityEngine.Object context, string format, params object[] args)
    {
    }

    // PORTED_RVA: 0x9e6c1e4
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void Warning(object message)
    {
    }

    // PORTED_RVA: 0x9e6c1e8
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void Warning(global::LdoeClient.Utils.LogChannel channel, object message)
    {
    }

    // PORTED_RVA: 0x9e6c1ec
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void Warning(object message, global::UnityEngine.Object context)
    {
    }

    // PORTED_RVA: 0x9e6c1f0
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void WarningFormat(string format, params object[] args)
    {
    }

    // PORTED_RVA: 0x9e6c1f4
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void WarningFormat(global::LdoeClient.Utils.LogChannel channel, string format, params object[] args)
    {
    }

    // PORTED_RVA: 0x9e6c1f8
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void WarningFormat(global::UnityEngine.Object context, string format, params object[] args)
    {
    }

    // PORTED_RVA: 0x9e6c1fc
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void Error(object message)
    {
    }

    // PORTED_RVA: 0x9e6c200
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void Error(global::LdoeClient.Utils.LogChannel channel, object message)
    {
    }

    // PORTED_RVA: 0x9e6c204
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void Error(object message, global::UnityEngine.Object context)
    {
    }

    // PORTED_RVA: 0x9e6c208
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void ErrorFormat(string format, params object[] args)
    {
    }

    // PORTED_RVA: 0x9e6c20c
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void ErrorFormat(global::LdoeClient.Utils.LogChannel channel, string format, params object[] args)
    {
    }

    // PORTED_RVA: 0x9e6c210
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void ErrorFormat(global::UnityEngine.Object context, string format, params object[] args)
    {
    }

    // PORTED_RVA: 0x9e6c214
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void Exception(global::System.Exception exception)
    {
    }

    // PORTED_RVA: 0x9e6c218
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void Exception(global::System.Exception exception, global::UnityEngine.Object context)
    {
    }

    // PORTED_RVA: 0x9e6c21c
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void Assertion(object message)
    {
    }

    // PORTED_RVA: 0x9e6c220
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void Assertion(object message, global::UnityEngine.Object context)
    {
    }

    // PORTED_RVA: 0x9e6c224
    [global::System.Diagnostics.ConditionalAttribute("LDOE_LOGS")]
    public static void BigStringPartial(string source, int lineLength = 800, string logPrefix = "", global::UnityEngine.LogType logType = (global::UnityEngine.LogType)(3))
    {
    }
}
