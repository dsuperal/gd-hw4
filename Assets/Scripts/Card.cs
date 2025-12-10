using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
public class Card : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public string suit;
    public int rank;

    public SpriteRenderer spriteRenderer;
    public Sprite faceSprite;
    public Sprite backSprite;

    private Vector3 startPos;
    private Transform startParent;
    private Pile startPile;
    private int originalSortingOrder;
    private const int dragSortingOrder = 1000;

    void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void FlipFaceUp() => spriteRenderer.sprite = faceSprite;
    public void FlipFaceDown() => spriteRenderer.sprite = backSprite;

    public bool IsRed() => suit == "H" || suit == "D";
    public bool IsOppositeColor(Card other) => IsRed() != other.IsRed();

    public void OnBeginDrag(PointerEventData eventData)
    {
        startPos = transform.position;
        startParent = transform.parent;
        startPile = startParent?.GetComponent<Pile>();

        // Only top card of tableau can be dragged
        if (startPile != null && startPile.pileType == Pile.PileType.Tableau)
        {
            if (startPile.GetTopCard() != this)
            {
                eventData.pointerDrag = null;
                return;
            }
        }

        originalSortingOrder = spriteRenderer.sortingOrder;
        spriteRenderer.sortingOrder = dragSortingOrder;
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector3 pos = Camera.main.ScreenToWorldPoint(eventData.position);
        pos.z = 0;
        transform.position = pos;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Pile targetPile = null;

        foreach (Pile pile in FindObjectsOfType<Pile>())
        {
            if (pile.GetComponent<Collider2D>().OverlapPoint(transform.position))
            {
                targetPile = pile;
                break;
            }
        }

        if (targetPile != null && targetPile.AddCard(this))
        {
            startPile?.RemoveCard(this);
        }
        else
        {
            transform.SetParent(startParent, true);
            transform.position = startPos;
        }

        spriteRenderer.sortingOrder = originalSortingOrder;
    }
}
