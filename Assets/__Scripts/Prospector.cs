using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Deck))]
[RequireComponent(typeof(JsonParseLayout))]
public class Prospector : MonoBehaviour
{
    private static Prospector S;

    [Header("Inscribed")]
    public float roundDelay = 2f;
    public List<float> silverCardChances = new List<float> { 1f, 1f, 0.5f, 0.25f, 0.125f };
    public List<float> goldCardChances = new List<float> { 1f, 1f, 0.5f, 0.25f, 0.125f };

    [Header("Dynamic")]
    public List<CardProspector> drawPile =
        new List<CardProspector>();

    public List<CardProspector> discardPile =
        new List<CardProspector>();

    public List<CardProspector> mine =
        new List<CardProspector>();

    public CardProspector target;

    private Deck deck;
    private ScoreManager scoreManager;
    [SerializeField] private ScoreBoard scoreBoard;
    private bool roundEnded = false;
    private JsonLayout jsonLayout;
    private Transform layoutAnchor;

    private Dictionary<int, CardProspector> mineIdToCardDict =
        new Dictionary<int, CardProspector>();

    void Start()
    {
        S = this;
        scoreManager = GetComponent<ScoreManager>();

        deck = GetComponent<Deck>();

        jsonLayout =
            GetComponent<JsonParseLayout>().layout;

        Camera camera = GetComponent<Camera>();
        if (camera != null)
            camera.orthographicSize = Mathf.Max(7f, 14.2f / camera.aspect);

        deck.InitDeck();

        Deck.Shuffle(ref deck.cards);

        drawPile = ConvertCardsToCardProspectors(deck.cards);

        LayoutMine();

        MoveToTarget(Draw());
    }

    List<CardProspector> ConvertCardsToCardProspectors(
        List<Card> cards)
    {
        List<CardProspector> result =
            new List<CardProspector>();

        foreach (Card card in cards)
        {
            if (card is CardProspector cp)
            {
                result.Add(cp);
            }
            else
            {
                Debug.LogError(
                    "PrefabCard is missing CardProspector."
                );
            }
        }

        return result;
    }

    public CardProspector Draw()
    {
        if (drawPile.Count == 0)
            return null;

        CardProspector cp = drawPile[0];

        drawPile.RemoveAt(0);
        UpdateDrawPile();

        return cp;
    }

    void LayoutMine()
    {
        if (layoutAnchor == null)
        {
            GameObject anchor =
                new GameObject("_LayoutAnchor");

            layoutAnchor = anchor.transform;
        }

        mine.Clear();
        mineIdToCardDict.Clear();

        List<CardProspector> potentialSpecialCards = new List<CardProspector>();

        foreach (JsonLayoutSlot slot in jsonLayout.slots)
        {
            CardProspector cp = Draw();

            if (cp == null)
            {
                Debug.LogError("Not enough cards for layout.");
                return;
            }

            cp.transform.SetParent(layoutAnchor);

            int row = 0;

            if (!string.IsNullOrEmpty(slot.layer) &&
                slot.layer.StartsWith("Row"))
            {
                int.TryParse(slot.layer.Substring(3), out row);
            }

            cp.transform.localPosition = new Vector3(
                slot.x * jsonLayout.multiplier.x,
                slot.y * jsonLayout.multiplier.y,
                -row
            );

            cp.faceUp = slot.faceUp;
            cp.GetComponent<Collider2D>().enabled = cp.faceUp;
            cp.layoutID = slot.id;
            cp.layoutSlot = slot;

            cp.state = eCardState.mine;

            cp.ApplyVisualSorting(
                slot.layer,
                mine.Count * 3
            );

            mine.Add(cp);
            potentialSpecialCards.Add(cp);

            mineIdToCardDict.Add(slot.id, cp);
        }

        AssignHiddenCards();
        AssignSpecialCards(potentialSpecialCards);
    }

    void AssignSpecialCards(List<CardProspector> potentialSpecialCards) {
        float rand = Random.value;
        foreach (float chance in silverCardChances) {
            if (rand <= chance && potentialSpecialCards.Count > 0) {
                int ndx = Random.Range(0, potentialSpecialCards.Count);
                CardProspector cp = potentialSpecialCards[ndx];
                potentialSpecialCards.RemoveAt(ndx);
                cp.ConvertToSilver();
            }
        }

        rand = Random.value;
        foreach (float chance in goldCardChances) {
            if (rand <= chance && potentialSpecialCards.Count > 0) {
                int ndx = Random.Range(0, potentialSpecialCards.Count);
                CardProspector cp = potentialSpecialCards[ndx];
                potentialSpecialCards.RemoveAt(ndx);
                cp.ConvertToGold();
            }
        }
    }

    void AssignHiddenCards()
    {
        foreach (CardProspector cp in mine)
        {
            cp.hiddenBy.Clear();

            if (cp.layoutSlot.hiddenBy == null)
                continue;

            foreach (int id in cp.layoutSlot.hiddenBy)
            {
                if (mineIdToCardDict.TryGetValue(
                    id, out CardProspector coveringCard))
                {
                    cp.hiddenBy.Add(coveringCard);
                }
            }
        }
    }

    private void Detach(CardProspector card)
    {
        if (drawPile.Remove(card)) UpdateDrawPile();
        if (!mine.Remove(card)) return;

        mineIdToCardDict.Remove(card.layoutID);
        card.hiddenBy.Clear();
        foreach (CardProspector remaining in mine)
        {
            if (remaining.hiddenBy.Remove(card) && remaining.hiddenBy.Count == 0)
            {
                remaining.faceUp = true;
                remaining.GetComponent<Collider2D>().enabled = true;
            }
        }
    }

    public void MoveToDiscard(CardProspector cp)
    {
        if (cp == null)
            return;

        Detach(cp);

        if (target == cp)
            target = null;

        if (!discardPile.Contains(cp))
            discardPile.Add(cp);

        cp.GetComponent<Collider2D>().enabled = false;
        cp.state = eCardState.discard;

        cp.transform.SetParent(layoutAnchor);

        cp.transform.localPosition = new Vector3(
            jsonLayout.discardPile.x *
                jsonLayout.multiplier.x,

            jsonLayout.discardPile.y *
                jsonLayout.multiplier.y,

            0
        );

        cp.faceUp = true;

        cp.ApplyVisualSorting(
            jsonLayout.discardPile.layer,
            discardPile.Count * 3
        );
    }

    public void MoveToTarget(CardProspector cp)
    {
        if (cp == null || cp == target)
            return;

        if (target != null)
        {
            MoveToDiscard(target);
        }

        Detach(cp);
        discardPile.Remove(cp);

        target = cp;

        cp.GetComponent<Collider2D>().enabled = true;
        cp.state = eCardState.target;

        cp.transform.SetParent(layoutAnchor);

        cp.transform.localPosition = new Vector3(
            jsonLayout.discardPile.x *
                jsonLayout.multiplier.x,

            jsonLayout.discardPile.y *
                jsonLayout.multiplier.y,

            -1
        );

        cp.faceUp = true;

        cp.ApplyVisualSorting("Target", 0);
    }

    public void UpdateDrawPile()
    {
        for (int i = 0; i < drawPile.Count; i++)
        {
            CardProspector cp = drawPile[i];

            cp.transform.SetParent(layoutAnchor);

            float x =
                jsonLayout.drawPile.x *
                jsonLayout.multiplier.x;

            x += jsonLayout.drawPile.xStagger * i;

            float y =
                jsonLayout.drawPile.y *
                jsonLayout.multiplier.y;

            cp.transform.localPosition = new Vector3(
                x, y, i * 0.1f
            );

            cp.GetComponent<Collider2D>().enabled = i == 0;
            cp.faceUp = false;

            cp.state = eCardState.drawpile;

            cp.ApplyVisualSorting(
                jsonLayout.drawPile.layer,
                -10 * i
            );
        }
    }

    public void SetMineFaceUps() {
        CardProspector coverCP;
        foreach (CardProspector cp in mine) {
            bool faceUp = true;
            foreach (int coverID in cp.layoutSlot.hiddenBy) {
                if (mineIdToCardDict.TryGetValue(coverID, out coverCP) &&
                    coverCP.state == eCardState.mine) {
                    faceUp = false;
                }
            }
            cp.faceUp = faceUp;
            cp.GetComponent<Collider2D>().enabled = faceUp;
        }
    }

    void CheckForGameOver() {
        if (mine.Count == 0) {
            GameOver(true);
            return;
        }

        if (drawPile.Count > 0) return;

        foreach (CardProspector cp in mine) {
            if (target.AdjacentTo(cp)) return;
        }

        GameOver(false);
    }

    void GameOver(bool won)
    {
        if (roundEnded)
            return;

        roundEnded = true;

        scoreManager.CompleteRound(won);

        if (won)
        {
            Debug.Log("Game Over. You won! :)");
            AudioManager.PLAY_WIN();
        }
        else
        {
            Debug.Log("Game Over. You Lost. :(");
            AudioManager.PLAY_LOSE();
        }

        UITextManager.GAME_OVER_UI(won);

        CardSpritesSO.RESET();
        Invoke(nameof(ReloadLevel), roundDelay);
    }

    void ReloadLevel() {
        SceneManager.LoadScene("__Prospector_Scene_0");
    }

    public static void CARD_CLICKED(CardProspector cp)
    {
        if (S == null || S.roundEnded || cp == null)
            return;

        switch (cp.state)
        {
            case eCardState.target:
                return;

            case eCardState.drawpile:
                CardProspector drawn = S.Draw();

                if (drawn == null)
                    return;

                S.scoreManager.EndRun();
                S.MoveToTarget(drawn);
                S.UpdateDrawPile();
                AudioManager.PLAY_CARD_DRAW();
                break;

            case eCardState.mine:
                if (!cp.faceUp || S.target == null)
                    return;

                if (!cp.AdjacentTo(S.target))
                    return;

                ScoreCardType scoreType = ScoreCardType.Normal;

                if (cp.cardType == eCardType.silver)
                    scoreType = ScoreCardType.Silver;

                if (cp.cardType == eCardType.gold)
                    scoreType = ScoreCardType.Gold;
                if (S.scoreBoard != null)
                {
                    S.scoreBoard.SetRunOrigin(
                        cp.transform.position,
                        S.GetComponent<Camera>()
                    );
                }
                S.scoreManager.RegisterCard(scoreType);

                S.MoveToTarget(cp);
                S.SetMineFaceUps();
                AudioManager.PLAY_CARD_CLICK();
                break;

            default:
                return;
        }

        S.CheckForGameOver();
    }

    void OnDestroy()
    {
        if (S == this)
        {
            S = null;
            CardSpritesSO.RESET();
        }
    }
}
