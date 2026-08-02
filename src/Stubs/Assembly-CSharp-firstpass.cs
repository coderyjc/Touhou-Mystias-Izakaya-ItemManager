using System;
using System.Reflection;

[assembly: AssemblyVersion("0.0.0.0")]

namespace GameData.CoreLanguage
{
    public class LanguageBase : Il2CppSystem.Object
    {
        public LanguageBase()
        {
        }

        public LanguageBase(string name, string description)
        {
        }

        public LanguageBase(IntPtr pointer)
            : base(pointer)
        {
        }

        public string Name
        {
            get { return null; }
        }

        public string Description
        {
            get { return null; }
        }

        public string BriefName
        {
            get { return null; }
        }

        public string BriefDescription
        {
            get { return null; }
        }
    }

    public class ObjectLanguageBase : LanguageBase
    {
        public ObjectLanguageBase()
        {
        }

        public ObjectLanguageBase(string name, string description, UnityEngine.Sprite visual)
        {
        }

        public ObjectLanguageBase(LanguageBase languageBase)
        {
        }

        public ObjectLanguageBase(IntPtr pointer)
            : base(pointer)
        {
        }

        public UnityEngine.Sprite Visual
        {
            get { return null; }
        }
    }
}
