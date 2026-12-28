using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
public class FilyaController : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler
{
    public Image filyaImage;
    public Sprite sleep;
    public Sprite normal;
    public Sprite happy;
    public Sprite sad;
    public Sprite sick;
    public Sprite eating;
    public Sprite takingPill;
    public HandController handController;
    public GameObject startPanel;
    public AudioSource purrAudio;
    public float alphaThreshold = 0.1f;
    private bool isEatingOrTakingPill = false;
    private bool gameStarted = false;
    private bool filyaAwake = false;
    private enum Need
    {
        None,
        Hungry,
        Sick
    }
    private Need currentNeed = Need.None;
    private bool IsInsideSprite(Vector2 screenPosition)
    {
        RectTransform rect = filyaImage.rectTransform;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rect, screenPosition, null, out Vector2 localPoint))
            return false;
        Rect rectArea = rect.rect;
        float x = Mathf.InverseLerp(rectArea.xMin, rectArea.xMax, localPoint.x);
        float y = Mathf.InverseLerp(rectArea.yMin, rectArea.yMax, localPoint.y);
        Sprite currentSprite = filyaImage.sprite;
        if (currentSprite == null)
            return false;
        Rect spriteRect = currentSprite.rect;
        int pixelX = Mathf.Clamp(
            Mathf.FloorToInt(x * spriteRect.width),
            0, (int)spriteRect.width - 1);
        int pixelY = Mathf.Clamp(
            Mathf.FloorToInt(y * spriteRect.height),
            0, (int)spriteRect.height - 1);
        Color pixel = currentSprite.texture.GetPixel(
            (int)spriteRect.x + pixelX,
            (int)spriteRect.y + pixelY);
        return pixel.a >= alphaThreshold;
    }
    void Start()
    {
        filyaImage.sprite = sleep;
    }
    public void StartGame()
    {
        if (gameStarted)
            return;
        gameStarted = true;
        startPanel.SetActive(false);
    }
    void Update()
    {
        if (!gameStarted || handController == null)
            return;
        if (!handController.hasItem && !isEatingOrTakingPill)
        {
            if (IsInsideSprite(Input.mousePosition))
                handController.handImage.sprite = handController.pettingHand;
            else
                handController.handImage.sprite = handController.normalHand;
        }
        if (purrAudio != null && purrAudio.isPlaying && !Input.GetMouseButton(0))
        {
            purrAudio.Stop();
        }
    }
    private IEnumerator NeedRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(30f);

            if (currentNeed == Need.None && !isEatingOrTakingPill)
            {
                int randomNeed = Random.Range(0, 2);

                if (randomNeed == 0)
                {
                    currentNeed = Need.Hungry;
                    filyaImage.sprite = sad;
                }
                else
                {
                    currentNeed = Need.Sick;
                    filyaImage.sprite = sick;
                }
            }
        }
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!gameStarted)
            return;
        if (!handController.hasItem &&
            !isEatingOrTakingPill &&
            IsInsideSprite(eventData.position))
        {
            handController.handImage.sprite = handController.pettingHand;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        StopPurring();

        if (!gameStarted)
            return;

        if (!handController.hasItem)
            handController.handImage.sprite = handController.normalHand;

        if (filyaAwake &&
            currentNeed == Need.None &&
            !isEatingOrTakingPill)
        {
            filyaImage.sprite = normal;
        }
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        if (!gameStarted)
            return;
        if (!IsInsideSprite(eventData.position))
            return;
        if (!filyaAwake)
        {
            filyaAwake = true;
            filyaImage.sprite = normal;
            StartCoroutine(NeedRoutine());
            return;
        }
        if (handController.selectedItem == "cheese")
        {
            if (currentNeed != Need.Hungry)
                return;
            handController.ClearItem();
            StartCoroutine(PlayItemAnimation(eating));
        }
        else if (handController.selectedItem == "pill")
        {
            if (currentNeed != Need.Sick)
                return;
            handController.ClearItem();
            StartCoroutine(PlayItemAnimation(takingPill));
        }
        else
        {
            if (currentNeed == Need.None)
            {
                filyaImage.sprite = happy;
                if (purrAudio != null && !purrAudio.isPlaying)
                    purrAudio.Play();
            }
        }
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        StopPurring();
        if (!gameStarted || !filyaAwake)
            return;
        if (!handController.hasItem &&
            !isEatingOrTakingPill &&
            currentNeed == Need.None)
        {
            filyaImage.sprite = normal;
        }
    }
    private void StopPurring()
    {
        if (purrAudio != null && purrAudio.isPlaying)
            purrAudio.Stop();
    }
    private IEnumerator PlayItemAnimation(Sprite itemSprite)
    {
        isEatingOrTakingPill = true;
        StopPurring();
        filyaImage.sprite = itemSprite;
        yield return new WaitForSeconds(1.5f);
        filyaImage.sprite = happy;
        currentNeed = Need.None;
        isEatingOrTakingPill = false;
    }
}
