using UnityEngine;
using UnityEngine.UI;
public class HandController : MonoBehaviour
{
    public RectTransform hand;
    public Canvas canvas;
    public Image handImage;
    public Sprite normalHand;
    public Sprite pettingHand;
    public Sprite cheeseHand;
    public Sprite pillHand;
    public bool hasItem = false;
    public string selectedItem = "";
    void Start()
    {
        Cursor.visible = false;
        handImage.sprite = normalHand;
    }
    void Update()
    {
        Vector2 position;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            Input.mousePosition,
            canvas.worldCamera,
            out position
        );
        hand.anchoredPosition = position;
        if (Input.GetMouseButtonDown(1) && hasItem)
        {
            ClearItem();
        }
    }
    public void SelectCheese()
    {
        hasItem = true;
        selectedItem = "cheese";
        handImage.sprite = cheeseHand;
    }
    public void SelectPill()
    {
        hasItem = true;
        selectedItem = "pill";
        handImage.sprite = pillHand;
    }
    public void ClearItem()
    {
        hasItem = false;
        selectedItem = "";
        handImage.sprite = normalHand;
    }
}