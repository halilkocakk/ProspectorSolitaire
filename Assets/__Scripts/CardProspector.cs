using System.Collections.Generic;
using UnityEngine;

public enum eCardState
{
    drawpile,
    mine,
    target,
    discard
}

public enum eCardType
{
    normal,
    silver,
    gold
}

public class CardProspector : Card
{
    [Header("Dynamic: CardProspector")]

    public eCardState state = eCardState.drawpile;
    public eCardType cardType = eCardType.normal;

    public List<CardProspector> hiddenBy =
        new List<CardProspector>();

    public int layoutID;

    public JsonLayoutSlot layoutSlot;

    public void ApplyVisualSorting(string layer, int order)
    {
        SpriteRenderer[] renderers =
            GetComponentsInChildren<SpriteRenderer>(true);

        foreach (SpriteRenderer renderer in renderers)
        {
            renderer.sortingLayerName = layer;

            if (renderer.gameObject == gameObject)
            {
                renderer.sortingOrder = order;
            }
            else if (renderer.gameObject.name == "back")
            {
                renderer.sortingOrder = order + 2;
            }
            else
            {
                renderer.sortingOrder = order + 1;
            }
        }
    }

    public override void OnMouseUpAsButton() {
        Prospector.CARD_CLICKED(this);
    }

    public void ConvertToSilver() {
        cardType = eCardType.silver;
        if (CardSpritesSO.FRONT_SILVER != null) {
            GetComponent<SpriteRenderer>().sprite = CardSpritesSO.FRONT_SILVER;
        }
        if (back != null && CardSpritesSO.BACK_SILVER != null) {
            back.GetComponent<SpriteRenderer>().sprite = CardSpritesSO.BACK_SILVER;
        }
    }

    public void ConvertToGold() {
        cardType = eCardType.gold;
        if (CardSpritesSO.FRONT_GOLD != null) {
            GetComponent<SpriteRenderer>().sprite = CardSpritesSO.FRONT_GOLD;
        }
        if (back != null && CardSpritesSO.BACK_GOLD != null) {
            back.GetComponent<SpriteRenderer>().sprite = CardSpritesSO.BACK_GOLD;
        }
    }
}
