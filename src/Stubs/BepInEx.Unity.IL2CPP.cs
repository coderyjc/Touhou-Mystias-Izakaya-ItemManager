using System.Reflection;
using BepInEx.Configuration;
using BepInEx.Logging;
using Il2CppInterop.Runtime.InteropTypes;

[assembly: AssemblyVersion("6.0.0.0")]

namespace BepInEx.Unity.IL2CPP
{
    public abstract class BasePlugin
    {
        public ManualLogSource Log
        {
            get { return null; }
        }

        public ConfigFile Config
        {
            get { return null; }
        }

        public abstract void Load();

        public virtual bool Unload()
        {
            return false;
        }

        public T AddComponent<T>()
            where T : Il2CppObjectBase
        {
            return null;
        }
    }
}
