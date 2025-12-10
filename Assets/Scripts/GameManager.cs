
using System.Collections.Generic;

using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject cardPrefab;
    public Transform[] tableauPiles;    // 8
    public Transform[] freeCellPiles;   // 4
    public Transform[] foundationPiles; // 4

    public Sprite[] cardFaceSprites;    // 52 sprites
    public Sprite cardBackSprite;

    private List<Card> deck = new List<Card>();

    private string[] suits = { "H", "D", "C", "S" };
    private string[] values = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };

    void Start()
    {
        SetupPiles();
        GenerateDeck();
        ShuffleDeck();
        DealAllCards();
    }

    void SetupPiles()
    {
        foreach (var t in tableauPiles)
            t.GetComponent<Pile>().pileType = Pile.PileType.Tableau;

        foreach (var f in freeCellPiles)
            f.GetComponent<Pile>().pileType = Pile.PileType.FreeCell;

        foreach (var f in foundationPiles)
            f.GetComponent<Pile>().pileType = Pile.PileType.Foundation;
    }

    void GenerateDeck()
    {
        deck.Clear();
        int spriteIndex = 0;

        foreach (string s in suits)
        {
            foreach (string v in values)
            {
                GameObject go = Instantiate(cardPrefab);
                Card card = go.GetComponent<Card>();
                card.suit = s;
                card.rank = ValueFromString(v);
                card.spriteRenderer = go.GetComponent<SpriteRenderer>();
                card.faceSprite = cardFaceSprites[spriteIndex];
                card.backSprite = cardBackSprite;
                card.FlipFaceUp();
                deck.Add(card);
                spriteIndex++;
            }
        }

        if (deck.Count != 52)
            Debug.LogError("Deck incomplete! Deck count: " + deck.Count);
    }

    void ShuffleDeck()
    {
        for (int i = 0; i < deck.Count; i++)
        {
            int j = Random.Range(i, deck.Count);
            (deck[i], deck[j]) = (deck[j], deck[i]);
        }
    }

    void DealAllCards()
    {
        int index = 0;

        // First 4 tableau piles: 7 cards
        for (int col = 0; col < 4; col++)
        {
            Pile pile = tableauPiles[col].GetComponent<Pile>();
            for (int i = 0; i < 7; i++)
            {
                pile.AddCard(deck[index], true); // ignore rules for initial deal
                index++;
            }
        }

        // Last 4 tableau piles: 6 cards
        for (int col = 4; col < 8; col++)
        {
            Pile pile = tableauPiles[col].GetComponent<Pile>();
            for (int i = 0; i < 6; i++)
            {
                pile.AddCard(deck[index], true);
                index++;
            }
        }

        // Debug check
        for (int t = 0; t < tableauPiles.Length; t++)
        {
            Debug.Log(tableauPiles[t].name + " has " +
                      tableauPiles[t].GetComponent<Pile>().cards.Count + " cards");
        }
    }

    int ValueFromString(string val)
    {
        switch (val)
        {
            case "A": return 1;
            case "J": return 11;
            case "Q": return 12;
            case "K": return 13;
            default: return int.Parse(val);
        }
    }
}
