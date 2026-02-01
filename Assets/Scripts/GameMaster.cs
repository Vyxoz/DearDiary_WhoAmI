using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Utility;

public class GameMaster : MonoBehaviour
{
    public static GameMaster Instance { get; private set; }

    public int currentLang;
    public int gameTurn = 0;
    public int reachingEndingTurn = 11;
    public int creditTurn = 12;
    public AudioSource bgm;
    public AudioSource sfx;

    public DictionaryDD dictionary;
    public event Action OnLanguageChanged;

    [SerializeField] private int cheerful, aggresive;

    public TextDD monologue, diaryText;

    private void Awake()
    {
        Instance = this;
    }


    #region System
    public void ChangeLanguage(int language)
    {
        currentLang = language;
        OnLanguageChanged?.Invoke();
    }
    public void PlaySFX(AudioClip clip)
    {
        if (sfx.isPlaying) return;
        sfx.PlayOneShot(clip);
    }
    #endregion


    #region Custom
    public bool GetHappyEnding()
    {
        return cheerful >= aggresive;
    }

    void AddCheerful(int amount)
    {
        cheerful += amount;
    }
    void AddAggresive(int amount)
    {
        aggresive += amount;
    }

    public void ChooseCheerful(string textKey)
    {
        StartCoroutine(ChooseMask(MaskChoice.Cheerful, textKey));
    }
    public void ChooseAggresive(string textKey)
    {
        StartCoroutine(ChooseMask(MaskChoice.Aggresive, textKey));
    }
    public void ChooseSad(string textKey)
    {
        StartCoroutine(ChooseMask(MaskChoice.Sad, textKey));
    }

    private IEnumerator ChooseMask(MaskChoice choice, string textKey)
    {
        switch (choice)
        {
            case MaskChoice.Cheerful:
                AddCheerful(2);
                break;
            case MaskChoice.Aggresive:
                AddAggresive(2);
                break;
            case MaskChoice.Sad:
                AddAggresive(1);
                AddCheerful(1);
                break;
            default:
                break;
        }
        diaryText.key = textKey;
        diaryText.StartWriting();

        gameTurn++;
        UIMaster.instance.anykey.gameObject.SetActive(false);
        yield return new WaitForSeconds(0.5f);
        while (!diaryText.doneWriting)
        {
            if (Keyboard.current.anyKey.wasPressedThisFrame ||
        Mouse.current.leftButton.wasPressedThisFrame ||
        Mouse.current.rightButton.wasPressedThisFrame)
            {
                diaryText.doneWriting = true;
            }
            yield return null;
        }
        UIMaster.instance.anykey.gameObject.SetActive(true);
        UIMaster.instance.anykey.ApplyText();
        yield return new WaitForEndOfFrame();
        yield return new WaitForSeconds(0.2f);
        yield return new WaitUntil(() => Keyboard.current.anyKey.wasPressedThisFrame || 
        Mouse.current.leftButton.wasPressedThisFrame ||
        Mouse.current.rightButton.wasPressedThisFrame);

        if (gameTurn >= reachingEndingTurn)
        {
            UIMaster.instance.StartEnding(GetEndingType());
            yield break;
        }
        else
        {
            UIMaster.instance.NextTurn(gameTurn);
        }
    }

    public void ResetGame()
    {
        gameTurn = 0;
        cheerful = 0;
        aggresive = 0;
        UIMaster.instance.ResetGame();
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public bool CreditTime()
    {
        return gameTurn == creditTurn;
    }

    public EndingType GetEndingType()
    {
        if (aggresive > cheerful) { return EndingType.Bad; }
        else return EndingType.Happy;
    }

    public int GetCurrentStatus()
    {
        if (cheerful < 3 && aggresive < 3 || cheerful == aggresive) return 5;

        if (aggresive > cheerful)
        {
            switch (aggresive)
            {
                case < 6:
                    return 0;
                case <= 10:
                    return 1;
                case > 10:
                    return 2;
            }
        }
        else if (cheerful > aggresive)
        {
            switch (cheerful)
            {
                case < 6:
                    return 3;
                case > 6:
                    return 4;
            }
        }

        return 5;
    }

    #endregion

}
