using System.Reflection;

[assembly: AssemblyVersion("0.0.0.0")]

namespace UnityEngine
{
    public class GUILayoutOption
    {
    }

    public class GUIStyle
    {
    }

    public class GUISkin
    {
        public GUIStyle button
        {
            get { return null; }
        }
    }

    public static class GUI
    {
        public class WindowFunction : Il2CppSystem.MulticastDelegate
        {
            public WindowFunction(System.IntPtr pointer)
                : base(pointer)
            {
            }

            public WindowFunction(Il2CppSystem.Object target, System.IntPtr method)
                : base(method)
            {
            }

            public void Invoke(int id)
            {
            }
        }

        public static int depth
        {
            get { return 0; }
            set { }
        }

        public static GUISkin skin
        {
            get { return null; }
        }

        public static void DragWindow(Rect position)
        {
        }

        public static Rect Window(int id, Rect screenRect, WindowFunction func, string text)
        {
            return screenRect;
        }
    }

    public static class GUILayout
    {
        public static Rect Window(int id, Rect screenRect, GUI.WindowFunction func, string text, params GUILayoutOption[] options)
        {
            return screenRect;
        }

        public static void BeginHorizontal(params GUILayoutOption[] options)
        {
        }

        public static void EndHorizontal()
        {
        }

        public static bool Toggle(bool value, string text, GUIStyle style, params GUILayoutOption[] options)
        {
            return value;
        }

        public static void Label(string text, params GUILayoutOption[] options)
        {
        }

        public static string TextField(string text, params GUILayoutOption[] options)
        {
            return text;
        }

        public static bool Button(string text, params GUILayoutOption[] options)
        {
            return false;
        }

        public static Vector2 BeginScrollView(Vector2 scrollPosition, params GUILayoutOption[] options)
        {
            return scrollPosition;
        }

        public static void EndScrollView()
        {
        }

        public static void Space(float pixels)
        {
        }

        public static GUILayoutOption Width(float width)
        {
            return null;
        }

        public static GUILayoutOption Height(float height)
        {
            return null;
        }
    }
}
