using System.Collections.Generic;
using UnityEngine;

public enum eCardState
{
    drawpile,
    mine,
    target,
    discard
}

public class CardProspector : Card
{
    [Header("Dynamic: CardProspector")]

    public eCardState state = eCardState.drawpile;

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
}
