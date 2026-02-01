using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Video;
using Utility;

public class UIMaster : MonoBehaviour
{
    public static UIMaster instance;

    public int currentTurn = 0;

    public Animator prologue, blackCurtain, maskCover, creditAnim;
    public Animator[] credits;

    public CanvasGroup curtain, girlRoom, diaryBook, ChooseMask;
    public GameObject prologueObj, returnRoomButton, writeButton;

    public TextDD agendaText, diaryText;

    public string[] agendaKeys, diaryCheerfulKeys, diaryAggresiveKeys, diarySadKeys, endingKeys;

    public ButtonDD cheerfulMask, aggresiveMask, sadMask;

    public Image[] roomTones, mcMask;

    public RawImage videoPlayer;
    public VideoPlayer badEndVid;
    public VideoPlayer happyEndVid;

    public AudioClip happyendaudio;
    public AudioClip badendaudio;
    public AudioClip normalaudio;

    public TextDD anykey;
    public CanvasGroup playagain;

    public void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        currentTurn = GameMaster.Instance.gameTurn;
        cheerfulMask.key = diaryCheerfulKeys[currentTurn];
        aggresiveMask.key = diaryAggresiveKeys[currentTurn];
        sadMask.key = diarySadKeys[currentTurn];
        agendaText.key = agendaKeys[currentTurn];
        agendaText.ApplyText();
        diaryText.EmptyText();
        ToggleGirlRoom(false);
        ToggleDiaryBook(false);
        
    }

    public void NewGame() { StartCoroutine(StartGame()); }

    public void ResetGame()
    {
        for (int i = 0; i < mcMask.Length; i++)
        {
            mcMask[i].gameObject.SetActive(i == 0);
        }

        currentTurn = GameMaster.Instance.gameTurn;
        ToggleGirlRoom(true);
        ToggleDiaryBook(false);
        GameMaster.Instance.bgm.clip = normalaudio;
        GameMaster.Instance.bgm.Play();
        prologue.SetTrigger("Reset");
        blackCurtain.SetBool("FadeOut", false);
        StartCoroutine(StartGame());
        agendaText.skipThis = false;
        agendaText.key = agendaKeys[currentTurn];
        agendaText.ApplyText();
        diaryText.EmptyText();
        sadMask.gameObject.SetActive(true);
        aggresiveMask.gameObject.SetActive(true);
        cheerfulMask.gameObject.SetActive(true);
    }

    IEnumerator StartGame()
    {
        playagain.alpha = 0;
        playagain.interactable = false;
        playagain.blocksRaycasts = false;
        GameMaster.Instance.ChangeLanguage(GameMaster.Instance.currentLang);
        for (int i = 0; i < roomTones.Length; i++)
        {
            roomTones[i].gameObject.SetActive(i == 5);
        }
        yield return new WaitUntil(() => prologue.GetCurrentAnimatorStateInfo(0).IsName("Beginning"));
        prologue.SetTrigger("Start");
        yield return new WaitForSeconds(2f);
        yield return new WaitUntil(() => prologue.GetCurrentAnimatorStateInfo(0).IsName("Finish"));
        FadeOutTurn();
    }

    public void FadeOutTurn()
    {
        StartCoroutine(StartTurn());
    }

    IEnumerator StartTurn()
    {
        blackCurtain.SetBool("FadeOut" , true); 
        yield return new WaitUntil(() => blackCurtain.GetCurrentAnimatorStateInfo(0).IsName("Out"));
        ToggleGirlRoom(true);
        ToggleDiaryBook(false);
    }

    public void ToggleCurtain(bool on)
    {
        curtain.alpha = on ? 1 : 0;
        curtain.interactable = on;
        curtain.blocksRaycasts = on;
    }

    public void ToggleDiaryBook(bool on)
    {
        anykey.gameObject.SetActive(false);
        diaryBook.alpha = on? 1 : 0;
        diaryBook.interactable = on;
        diaryBook.blocksRaycasts = on;
    }

    public void ToggleDiaryButtons(bool on)
    {
        returnRoomButton.SetActive(on);
        writeButton.SetActive(on);
    }

    public void ToggleGirlRoom(bool on)
    {
        girlRoom.interactable = on;
        girlRoom.blocksRaycasts = on;
    }

    public void ToggleChooseMask(bool on)
    {
        ChooseMask.alpha = on? 1 : 0;
        ChooseMask.interactable = on;
        ChooseMask.blocksRaycasts = on;
    }

    public void ContinueDay()
    {
        StartCoroutine(ChoosingMask());
    }

    IEnumerator ChoosingMask()
    {
        maskCover.SetTrigger("Uncover");
        yield return new WaitUntil(() => maskCover.GetCurrentAnimatorStateInfo(0).IsName("Uncovered"));
        ToggleChooseMask(true);
    }

    public void ChooseSocialMask(int mask)
    {
        switch ((MaskChoice)mask)
        {
            case MaskChoice.Cheerful:
                GameMaster.Instance.ChooseCheerful(diaryCheerfulKeys[currentTurn]);
                break;
            case MaskChoice.Aggresive:
                GameMaster.Instance.ChooseAggresive(diaryAggresiveKeys[currentTurn]);
                break;
            case MaskChoice.Sad:
                GameMaster.Instance.ChooseSad(diarySadKeys[currentTurn]);
                break;
            default:
                break;
        }
    }

    public void CoverMaskChoices()
    {
        maskCover.SetTrigger("Cover");
        ToggleChooseMask(false);
    }

    public void NextTurn(int turn)
    {
        currentTurn = turn;

        cheerfulMask.key = diaryCheerfulKeys[currentTurn];
        aggresiveMask.key = diaryAggresiveKeys[currentTurn];
        sadMask.key = diarySadKeys[currentTurn];
        agendaText.key = agendaKeys[currentTurn];
        agendaText.ApplyText();
        diaryText.EmptyText();

        for (int i = 0; i < roomTones.Length; i++)
        {
            roomTones[i].gameObject.SetActive(GameMaster.Instance.GetCurrentStatus() == i);
        }

        ToggleDiaryBook(false);
        ToggleGirlRoom(true);
        ToggleCurtain(true);

        StartCoroutine(StartTurn());
    }

    public void StartEnding(EndingType ending)
    {
        currentTurn++;
        GameMaster.Instance.bgm.Stop();
        mcMask[0].gameObject.SetActive(false);
        for (int i = 0; i < roomTones.Length; i++)
        {
            roomTones[i].gameObject.SetActive(GameMaster.Instance.GetCurrentStatus() == i);
        }
        agendaText.EmptyText();
        agendaText.skipThis = true;
        diaryText.EmptyText();
        if (!GameMaster.Instance.CreditTime())
        {
            sadMask.gameObject.SetActive(false);
            switch (ending)
            {
                case EndingType.Happy:
                    for (int i = 0; i < roomTones.Length; i++)
                    {
                        roomTones[i].gameObject.SetActive(i == 4);
                    }
                    cheerfulMask.key = diaryCheerfulKeys[currentTurn];
                    aggresiveMask.gameObject.SetActive(false);
                    mcMask[1].gameObject.SetActive(true);
                    GameMaster.Instance.bgm.clip = happyendaudio;
                    break;
                case EndingType.Bad:
                    for (int i = 0; i < roomTones.Length; i++)
                    {
                        roomTones[i].gameObject.SetActive(i == 2);
                    }
                    aggresiveMask.key = diaryAggresiveKeys[currentTurn];
                    cheerfulMask.gameObject.SetActive(false);
                    mcMask[2].gameObject.SetActive(true);
                    GameMaster.Instance.bgm.clip = badendaudio;
                    break;
                default:
                    break;
            }
            diaryText.EmptyText();
            ToggleDiaryBook(false);
            ToggleGirlRoom(true);
            ToggleCurtain(true);

            StartCoroutine(StartTurn());
        }
        else
        {
            switch (ending)
            {
                case EndingType.Happy:
                    for (int i = 0; i < roomTones.Length; i++)
                    {
                        roomTones[i].gameObject.SetActive(i == 4);
                    }
                    diaryText.key = endingKeys[0];
                    
                    break;
                case EndingType.Bad:
                    for (int i = 0; i < roomTones.Length; i++)
                    {
                        roomTones[i].gameObject.SetActive(i == 2);
                    }
                    diaryText.key = endingKeys[1];
                    break;
                default:
                    break;
            }
            StartCoroutine(PlayEnding());
        }

        GameMaster.Instance.bgm.Play();
    }

    IEnumerator PlayEnding()
    {
        anykey.gameObject.SetActive(false);
        diaryText.StartWriting();
        yield return new WaitForSeconds(1);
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
        anykey.gameObject.SetActive(true);
        anykey.ApplyText();
        yield return new WaitForEndOfFrame();
        yield return new WaitForSeconds(0.5f);
        yield return new WaitUntil(() => Keyboard.current.anyKey.wasPressedThisFrame ||
        Mouse.current.leftButton.wasPressedThisFrame ||
        Mouse.current.rightButton.wasPressedThisFrame);
        videoPlayer.gameObject.SetActive(true);
        GameMaster.Instance.bgm.Stop();
        if (GameMaster.Instance.GetEndingType() == EndingType.Happy)
        {
            yield return null;
            badEndVid.frame = 0;
            yield return null;
            happyEndVid.Play();
            yield return new WaitForSeconds(2);
            yield return new WaitUntil(() => !happyEndVid.isPlaying);
        }
        else
        {
            yield return null;
            badEndVid.frame = 0;
            yield return null;
            badEndVid.Play();
            yield return new WaitForSeconds(2);
            yield return new WaitUntil(() => !badEndVid.isPlaying);
        }
        creditAnim.gameObject.SetActive(true);

        creditAnim.SetTrigger("Credit");
        yield return new WaitUntil(() => creditAnim.GetCurrentAnimatorStateInfo(0).IsName("Finish"));
        playagain.alpha = 1;
        playagain.interactable = true;
        playagain.blocksRaycasts = true;
        GameMaster.Instance.ChangeLanguage(GameMaster.Instance.currentLang);
        yield return null;
    }
}