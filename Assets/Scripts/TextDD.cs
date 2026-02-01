using UnityEngine;
using TMPro;
using System.Collections;
using Utility;

public class TextDD : MonoBehaviour
{
    public AudioClip sfx;
    public TextMeshProUGUI tmproUI;
    public string key;
    public string originalText;
    public bool skipThis;

    public bool doneWriting = false;

    private void Start()
    {
        GameMaster.Instance.OnLanguageChanged += ApplyText;
    }

    private void OnDestroy()
    {
        GameMaster.Instance.OnLanguageChanged -= ApplyText;
    }

    public void EmptyText()
    {
        tmproUI.text = "";
    }

    public void ApplyText()
    {
        UpdateText();
        if (!skipThis)
        {
            tmproUI.text = originalText;
        }
    }

    private void UpdateText()
    {
        originalText = GameMaster.Instance.dictionary.GetValue(key, (Language)GameMaster.Instance.currentLang);
    }

    public void StartWriting()
    {
        StartCoroutine(WriteText());
    }

    IEnumerator WriteText()
    {
        doneWriting = false;
        EmptyText();
        UpdateText();

        for (int i = 0; i <= originalText.Length; i++)
        {
            if (i == originalText.Length) break;
            GameMaster.Instance.PlaySFX(sfx);
            if (doneWriting) { tmproUI.text = originalText; yield break; }
            else tmproUI.text += originalText[i];
            yield return new WaitForSeconds(0.05f);
        }

        doneWriting = true;
        yield return null;
    }
}
