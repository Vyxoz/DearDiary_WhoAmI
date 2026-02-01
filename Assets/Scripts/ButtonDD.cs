using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonDD : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    public AudioClip hover;
    public AudioClip click;

    public string key;

    public void OnPointerClick(PointerEventData eventData)
    {
        GameMaster.Instance.PlaySFX(click);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        GameMaster.Instance.PlaySFX(hover);
    }
}
