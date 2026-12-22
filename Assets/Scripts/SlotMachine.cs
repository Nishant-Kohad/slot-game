using System.Collections;
using UnityEngine;
using TMPro;

// One row of the payout table: which picture, and how much it pays
[System.Serializable]
public class SymbolPayout
{
    public Sprite sprite;
    public int multiplier;
}

public class SlotMachine : MonoBehaviour
{
    // The three reels, in order: Reel1, Reel2, Reel3
    [SerializeField] private ReelController[] reels;

    // Text that shows the result of each spin
    [SerializeField] private TMP_Text resultText;

    // Text that shows the player's credits
    [SerializeField] private TMP_Text balanceText;

    // How often each symbol comes up, by position in the Symbols list.
    // Order: 0 = 7, 1 = cherries, 2 = bell, 3 = BAR.
    [SerializeField] private int[] symbolWeights = { 1, 2, 2, 2 };

    // Which picture pays how much. Each entry needs its sprite and multiplier.
    [SerializeField] private SymbolPayout[] payoutTable;

    // Credits the player starts with, and the amount bet on each spin
    [SerializeField] private int startingCredits = 100;
    [SerializeField] private int betPerSpin = 10;

    // How long all reels spin before the first one stops
    [SerializeField] private float timeBeforeFirstStop = 1f;

    // Time between one reel stopping and the next one starting to stop
    [SerializeField] private float delayBetweenStops = 0.5f;

    private int credits;
    private bool isBusy = false;

    private void Start()
    {
        credits = startingCredits;
        resultText.text = "Press Spin to play";
        UpdateBalance();
    }

    // Called by the Spin button
    public void Spin()
    {
        if (isBusy) return;

        // Stop the player spinning when they have no credits left for the bet
        if (credits < betPerSpin)
        {
            resultText.text = "Not enough credits";
            return;
        }

        // Take the bet before the spin starts
        credits -= betPerSpin;
        UpdateBalance();

        StartCoroutine(SpinRoutine());
    }

    private IEnumerator SpinRoutine()
    {
        isBusy = true;
        resultText.text = "Spinning...";

        // Decide every reel's result first, using weighted RNG
        int[] indices = new int[reels.Length];
        for (int i = 0; i < reels.Length; i++)
        {
            indices[i] = PickWeightedIndex();
            reels[i].StartSpin();
        }

        yield return new WaitForSeconds(timeBeforeFirstStop);

        // Stop the reels one at a time, each on its chosen symbol
        for (int i = 0; i < reels.Length; i++)
        {
            reels[i].StopOn(indices[i]);
            yield return new WaitForSeconds(delayBetweenStops);
        }

        // Wait until every reel has finished moving
        while (AnyReelSpinning())
        {
            yield return null;
        }

        // Read the picture that is actually on screen for each reel
        Sprite[] visiblePictures = new Sprite[reels.Length];
        for (int i = 0; i < reels.Length; i++)
        {
            visiblePictures[i] = reels[i].GetVisibleSprite();
        }

        CheckWin(visiblePictures);
        isBusy = false;
    }

    // Picks a symbol index at random. A symbol with weight 2 is twice as likely as one with weight 1.
    private int PickWeightedIndex()
    {
        int totalWeight = 0;
        foreach (int weight in symbolWeights)
        {
            totalWeight += weight;
        }

        int roll = Random.Range(0, totalWeight);

        for (int i = 0; i < symbolWeights.Length; i++)
        {
            roll -= symbolWeights[i];
            if (roll < 0)
            {
                return i;
            }
        }

        return 0;
    }

    private bool AnyReelSpinning()
    {
        foreach (ReelController reel in reels)
        {
            if (reel.IsSpinning) return true;
        }
        return false;
    }

    // A win is when every reel shows the same picture. The payout is bet x multiplier.
    private void CheckWin(Sprite[] pictures)
    {
        for (int i = 1; i < pictures.Length; i++)
        {
            if (pictures[i] != pictures[0])
            {
                resultText.text = "No win, try again";
                UpdateBalance();
                return;
            }
        }

        int multiplier = GetMultiplier(pictures[0]);
        int payout = multiplier * betPerSpin;
        credits += payout;
        resultText.text = "WIN! +" + payout;
        UpdateBalance();
    }

    // Looks up how much a picture pays. Returns 0 if the picture is not in the payout table.
    private int GetMultiplier(Sprite picture)
    {
        foreach (SymbolPayout entry in payoutTable)
        {
            if (entry.sprite == picture)
            {
                return entry.multiplier;
            }
        }

        Debug.LogWarning("Picture missing from payout table: " + picture.name);
        return 0;
    }

    // Refreshes the on-screen credit count
    private void UpdateBalance()
    {
        balanceText.text = "Credits: " + credits;
    }
}