using System;
using System.Reflection;

[assembly: AssemblyVersion("1.5.3.0")]

namespace Il2CppInterop.Runtime.InteropTypes
{
    public class Il2CppObjectBase
    {
        public Il2CppObjectBase()
        {
        }

        public Il2CppObjectBase(IntPtr pointer)
        {
        }

        public T Cast<T>()
            where T : Il2CppObjectBase
        {
            return null;
        }

        public T TryCast<T>()
            where T : Il2CppObjectBase
        {
            return null;
        }
    }
}

namespace Il2CppInterop.Runtime
{
    public static class DelegateSupport
    {
        public static TIl2Cpp ConvertDelegate<TIl2Cpp>(Delegate delegateToConvert)
            where TIl2Cpp : InteropTypes.Il2CppObjectBase
        {
            return null;
        }
    }
}

namespace Il2CppInterop.Runtime.Attributes
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false)]
    public sealed class HideFromIl2CppAttribute : Attribute
    {
    }
}
