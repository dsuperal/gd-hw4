using UnityEngine;

public class GamesRules : MonoBehaviour
{
    public bool CanPlaceOnPile(Card card, Pile pile)
    {
        if (pile.pileType == Pile.PileType.Tableau)
            return CanPlaceOnTableau(card, pile);
        if (pile.pileType == Pile.PileType.Foundation)
            return CanPlaceOnFoundation(card, pile);
        if (pile.pileType == Pile.PileType.FreeCell)
            return CanPlaceOnFreeCell(card, pile);
        return false;
    }

    private bool CanPlaceOnTableau(Card card, Pile pile)
    {
        Card top = pile.GetTopCard();
        if (top == null) return true;
        return top.rank == card.rank + 1 && top.IsOppositeColor(card);
    }

    private bool CanPlaceOnFoundation(Card card, Pile pile)
    {
        Card top = pile.GetTopCard();
        if (top == null) return card.rank == 1; // Ace
        return top.suit == card.suit && card.rank == top.rank + 1;
    }

    private bool CanPlaceOnFreeCell(Card card, Pile pile)
    {
        return pile.cards.Count == 0;
    }
}
