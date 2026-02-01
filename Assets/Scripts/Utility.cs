using System;
using UnityEngine;


namespace Utility
{
    [Serializable]
    public enum Language
    {
        ID = 0,
        ENG = 1,
        JP = 2,
    }

    public enum BGTone
    {
        Normal,
        LittleCheerful,
        Cheerful,
        LittleDark,
        Dark
    }

    [Serializable]
    public enum MaskChoice
    {
        Cheerful = 0,
        Aggresive = 1,
        Sad = 2,
    }

    public enum EndingType
    {
        Happy,
        Bad,
    }

    [Serializable]
    public struct LanguageData
    {

        public string key;
        public string id;
        public string eng;
        public string jp;
    }
}
