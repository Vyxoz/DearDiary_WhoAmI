using UnityEngine;
using Utility;

[CreateAssetMenu(fileName = "Dictionary", menuName = "Scriptable Objects/Dictionary")]
public class DictionaryDD : ScriptableObject
{
    public LanguageData[] languageDatas;

    public string GetValue(string key, Language language)
    {
        foreach (var item in languageDatas)
        {
            if  (key == item.key)
            {
                switch (language)
                {
                    case Language.ID:
                        return item.id;
                    case Language.ENG:
                        return item.eng;
                    case Language.JP:
                        return item.jp;
                    default:
                        break;
                }
            }
        }
        return "NaN";
    }
}
