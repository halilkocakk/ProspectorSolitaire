using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(JsonParseDeck))]
public class Deck : MonoBehaviour {
    [Header("Inscribed")]
    public CardSpritesSO cardSprites;
    public GameObject prefabCard;
    public GameObject prefabSprite;
    public bool startFaceUp = true;

    [Header("Dynamic")]
    public Transform deckAnchor;
    public List<Card> cards;

    public static GameObject SPRITE_PREFAB { get; private set; }

    void Start() {
        if (GetComponent<Prospector>() != null) return;
        InitDeck();
        Shuffle(ref cards);
    }

    public void InitDeck() {
        SPRITE_PREFAB = prefabSprite;
        if (cardSprites != null) cardSprites.Init();

        if (deckAnchor == null) {
            deckAnchor = new GameObject("_Deck").transform;
        }
        MakeCards();
    }

    void MakeCards() {
        cards = new List<Card>();
        string suits = "CDHS";
        for (int i = 0; i < 4; i++) {
            for (int j = 1; j <= 13; j++) {
                Card c = MakeCard(suits[i], j);
                cards.Add(c);
                c.transform.position = new Vector3((j - 7) * 3, (i - 1.5f) * 4, 0);
            }
        }
    }

    Card MakeCard(char suit, int rank) {
        GameObject go = Instantiate(prefabCard, deckAnchor);
        Card card = go.GetComponent<Card>();
        card.Init(suit, rank, startFaceUp);
        if (cardSprites != null) card.BuildVisuals(cardSprites, startFaceUp);
        return card;
    }

    public static void Shuffle(ref List<Card> refCards) {
        List<Card> tCards = new List<Card>();
        while (refCards.Count > 0) {
            int ndx = Random.Range(0, refCards.Count);
            tCards.Add(refCards[ndx]);
            refCards.RemoveAt(ndx);
        }
        refCards = tCards;
    }
}
