// PORTED_CLASS: UniWebViewLogger
using UnityEngine;

public class UniWebViewLogger
{
    public enum Level
    {
        Verbose = 0,
        Debug = 10,
        Info = 20,
        Critical = 80,
        Off = 99
    }

    private static UniWebViewLogger instance;
    private Level level;

    public Level LogLevel
    {
        // PORTED_RVA: 0x954db6c
        get
        {
            return level;
        }
        // PORTED_RVA: 0x954db74
        set
        {
            Log(Level.Off, "Setting UniWebView logger level to: " + value);
            level = value;
            UniWebViewInterface.SetLogLevel((int)value);
        }
    }

    public static UniWebViewLogger Instance
    {
        // PORTED_RVA: 0x9549a3c
        get
        {
            if (instance == null)
            {
                instance = new UniWebViewLogger(Level.Critical);
            }
            return instance;
        }
    }

    // PORTED_RVA: 0x954dd30
    private UniWebViewLogger(Level level)
    {
        this.level = level;
    }

    // PORTED_RVA: 0x954dd58
    public void Verbose(string message)
    {
        Log(Level.Verbose, message);
    }

    // PORTED_RVA: 0x954dd64
    public void Debug(string message)
    {
        Log(Level.Debug, message);
    }

    // PORTED_RVA: 0x9549acc
    public void Info(string message)
    {
        Log(Level.Info, message);
    }

    // PORTED_RVA: 0x9549ad8
    public void Critical(string message)
    {
        Log(Level.Critical, message);
    }

    // PORTED_RVA: 0x954dc54
    private void Log(Level level, string message)
    {
        if (level >= this.level)
        {
            string message2 = "<UniWebView> " + message;
            if (level == Level.Critical)
            {
                UnityEngine.Debug.LogError(message2);
            }
            else
            {
                UnityEngine.Debug.Log(message2);
            }
        }
    }
}
