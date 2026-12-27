using System.Collections.Generic;
using UnityEngine;

public class Card : MonoBehaviour {
    [Header("Dynamic")]
    public char suit;
    public int rank;
    public Color color = Color.black;
    public string colS = "Black";
    public GameObject back;
    public JsonCard def;

    public List<GameObject> decoGOs = new List<GameObject>();
    public List<GameObject> pipGOs = new List<GameObject>();

    public void Init(char eSuit, int eRank, bool startFaceUp = true) {
        gameObject.name = eSuit.ToString() + eRank;
        suit = eSuit;
        rank = eRank;

        if (suit == 'D' || suit == 'H') {
            colS = "Red";
            color = Color.red;
        }

        def = JsonParseDeck.GET_CARD_DEF(rank);
    }

    public bool faceUp {
        get => back == null || !back.activeSelf;
        set { if (back != null) back.SetActive(!value); }
    }

    public void BuildVisuals(CardSpritesSO sprites, bool showFront) {
        GetComponent<SpriteRenderer>().sprite = sprites.cardFront;
        Sprite symbol = CardSpritesSO.SUITS[suit];
        foreach (JsonPip item in JsonParseDeck.DECORATORS) {
            Sprite sprite = item.type == "letter" ? CardSpritesSO.RANKS[rank] : symbol;
            decoGOs.Add(AddSprite(sprite, color, item));
        }
        foreach (JsonPip pip in def.pips)
            pipGOs.Add(AddSprite(symbol, color, pip));
        if (!string.IsNullOrEmpty(def.face))
            pipGOs.Add(AddSprite(CardSpritesSO.GET_FACE(def.face + suit), Color.white));

        back = AddSprite(sprites.cardBack, Color.white);
        back.name = "back";
        faceUp = showFront;
    }

    GameObject AddSprite(Sprite sprite, Color tint, JsonPip pip = null) {
        GameObject child = Instantiate(Deck.SPRITE_PREFAB, transform);
        child.name = sprite.name;
        SpriteRenderer renderer = child.GetComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = tint;
        renderer.sortingOrder = 1;
        child.transform.localPosition = pip?.loc ?? Vector3.zero;
        child.transform.localScale = Vector3.one * (pip?.scale ?? 1f);
        if (pip != null && pip.flip) child.transform.localRotation = Quaternion.Euler(0, 0, 180);
        return child;
    }

    public virtual void SetLocalPos(Vector3 v) {
        transform.localPosition = v;
    }

    public virtual void OnMouseUpAsButton() {
        print(name);
    }

    public bool AdjacentTo(Card otherCard, bool wrap = true) {
        if (!faceUp || !otherCard.faceUp) return false;

        if (Mathf.Abs(rank - otherCard.rank) == 1) return true;

        if (wrap) {
            if (rank == 1 && otherCard.rank == 13) return true;
            if (rank == 13 && otherCard.rank == 1) return true;
        }

        return false;
    }
}
