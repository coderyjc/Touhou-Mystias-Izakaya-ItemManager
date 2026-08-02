using System;
using System.Reflection;
using Il2CppInterop.Runtime.InteropTypes;

[assembly: AssemblyVersion("0.0.0.0")]

namespace UnityEngine
{
    public class Object : Il2CppObjectBase
    {
        public Object()
        {
        }

        public Object(IntPtr pointer)
            : base(pointer)
        {
        }
    }

    public class Component : Object
    {
        public Component()
        {
        }

        public Component(IntPtr pointer)
            : base(pointer)
        {
        }
    }

    public class Behaviour : Component
    {
        public Behaviour()
        {
        }

        public Behaviour(IntPtr pointer)
            : base(pointer)
        {
        }
    }

    public class MonoBehaviour : Behaviour
    {
        public MonoBehaviour()
        {
        }

        public MonoBehaviour(IntPtr pointer)
            : base(pointer)
        {
        }
    }

    public class Sprite : Object
    {
        public Sprite()
        {
        }

        public Sprite(IntPtr pointer)
            : base(pointer)
        {
        }
    }

    public struct Rect
    {
        public float x;
        public float y;
        public float width;
        public float height;

        public Rect(float x, float y, float width, float height)
        {
            this.x = x;
            this.y = y;
            this.width = width;
            this.height = height;
        }
    }

    public struct Vector2
    {
        public float x;
        public float y;

        public Vector2(float x, float y)
        {
            this.x = x;
            this.y = y;
        }

        public static Vector2 zero
        {
            get { return new Vector2(0f, 0f); }
        }
    }

    public enum KeyCode
    {
        F1 = 282
    }
}
