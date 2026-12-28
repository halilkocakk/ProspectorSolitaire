using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "CardSprites",
    menuName = "ScriptableObjects/CardSpritesSO"
)]
public class CardSpritesSO : ScriptableObject
{
    [Header("Card Stock")]
    public Sprite cardBack;
    public Sprite cardBackGold;
    public Sprite cardFront;
    public Sprite cardFrontGold;
    public Sprite cardBackSilver;
    public Sprite cardFrontSilver;

    [Header("Suits")]
    public Sprite suitClub;
    public Sprite suitDiamond;
    public Sprite suitHeart;
    public Sprite suitSpade;

    [Header("Pip Sprites")]
    public Sprite[] faceSprites;
    public Sprite[] rankSprites;

    private static CardSpritesSO S;

    public static Dictionary<char, Sprite> SUITS
    {
        get;
        private set;
    }

    public void Init()
    {
        S = this;

        SUITS = new Dictionary<char, Sprite>()
        {
            { 'C', suitClub },
            { 'D', suitDiamond },
            { 'H', suitHeart },
            { 'S', suitSpade }
        };
    }

    public static Sprite[] RANKS
    {
        get { return S.rankSprites; }
    }

    public static Sprite GET_FACE(string name)
    {
        foreach (Sprite sprite in S.faceSprites)
        {
            if (sprite != null && sprite.name == name)
                return sprite;
        }

        return null;
    }

    public static Sprite BACK
    {
        get { return S.cardBack; }
    }

    public static Sprite FRONT_GOLD { get { return S.cardFrontGold; } }
    public static Sprite BACK_GOLD { get { return S.cardBackGold; } }
    public static Sprite FRONT_SILVER { get { return S.cardFrontSilver; } }
    public static Sprite BACK_SILVER { get { return S.cardBackSilver; } }

    public static void RESET()
    {
        S = null;
        SUITS = null;
    }
}
