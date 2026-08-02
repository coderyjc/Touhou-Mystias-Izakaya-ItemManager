using System;
using System.Reflection;

[assembly: AssemblyVersion("6.0.0.0")]

namespace BepInEx
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public sealed class BepInPlugin : Attribute
    {
        public BepInPlugin(string guid, string name, string version)
        {
        }
    }
}

namespace BepInEx.Configuration
{
    public sealed class ConfigFile
    {
    }
}

namespace BepInEx.Logging
{
    public sealed class ManualLogSource
    {
        public void LogInfo(object data)
        {
        }

        public void LogWarning(object data)
        {
        }

        public void LogError(object data)
        {
        }
    }
}
