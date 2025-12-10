using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Pile : MonoBehaviour
{
    public enum PileType { Tableau, FreeCell, Foundation }
    public PileType pileType;

    public List<Card> cards = new List<Card>();
    public float cascadeSpacing = 0.35f; // vertical overlap for tableau

    // Add card to pile
    public bool AddCard(Card card, bool ignoreRules = false)
    {
        if (!ignoreRules && !CanAddCard(card))
            return false;

        cards.Add(card);
        card.transform.SetParent(transform, true);
        UpdatePositions();
        return true;
    }

    // Remove card from pile
    public void RemoveCard(Card card)
    {
        if (cards.Contains(card))
            cards.Remove(card);

        UpdatePositions();
    }

    // Top card of the pile
    public Card GetTopCard()
    {
        if (cards.Count == 0) return null;
        return cards[cards.Count - 1];
    }

    // Can card be placed on this pile
    public bool CanAddCard(Card card)
    {
        if (card == null) return false;

        switch (pileType)
        {
            case PileType.Tableau:
                if (cards.Count == 0) return true;
                Card top = GetTopCard();
                return top.IsOppositeColor(card) && top.rank == card.rank + 1;

            case PileType.FreeCell:
                return cards.Count == 0;

            case PileType.Foundation:
                if (cards.Count == 0) return card.rank == 1; // Ace first
                top = GetTopCard();
                return top.suit == card.suit && card.rank == top.rank + 1;
        }

        return false;
    }

    // Update card positions visually
    public void UpdatePositions()
    {
        for (int i = 0; i < cards.Count; i++)
        {
            if (pileType == PileType.Tableau)
            {
                cards[i].transform.localPosition = new Vector3(0f, -cascadeSpacing * i, 0f);
                cards[i].transform.SetSiblingIndex(i);
            }
            else
            {
                cards[i].transform.localPosition = Vector3.zero;
                if (i == cards.Count - 1)
                    cards[i].transform.SetAsLastSibling();
            }
        }
    }
}
