using System;
using System.Reflection;

[assembly: AssemblyVersion("4.0.0.0")]

namespace Il2CppSystem
{
    public class Object : Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase
    {
        public Object()
        {
        }

        public Object(IntPtr pointer)
            : base(pointer)
        {
        }
    }

    public class Delegate : Object
    {
        public Delegate(IntPtr pointer)
            : base(pointer)
        {
        }
    }

    public class MulticastDelegate : Delegate
    {
        public MulticastDelegate(IntPtr pointer)
            : base(pointer)
        {
        }
    }
}

namespace Il2CppSystem.Collections.Generic
{
    public class IEnumerable<T> : Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase
    {
        public IEnumerable(IntPtr pointer)
            : base(pointer)
        {
        }

        public IEnumerator<T> GetEnumerator()
        {
            return null;
        }
    }

    public class IEnumerator<T> : Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase
    {
        public IEnumerator(IntPtr pointer)
            : base(pointer)
        {
        }

        public T Current
        {
            get { return default(T); }
        }
    }
}

namespace Il2CppSystem.Collections
{
    public class IEnumerable : Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase
    {
        public IEnumerable(IntPtr pointer)
            : base(pointer)
        {
        }

        public IEnumerator GetEnumerator()
        {
            return null;
        }
    }

    public class IEnumerator : Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase
    {
        public IEnumerator(IntPtr pointer)
            : base(pointer)
        {
        }

        public Il2CppSystem.Object Current
        {
            get { return null; }
        }

        public bool MoveNext()
        {
            return false;
        }

        public void Reset()
        {
        }
    }
}
