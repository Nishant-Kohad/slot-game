using System.Collections;
using UnityEngine;
using TMPro;

public class SlotMachine : MonoBehaviour
{
    // The three reels, in order: Reel1, Reel2, Reel3
    [SerializeField] private ReelController[] reels;

    // The text on screen that shows the result
    [SerializeField] private TMP_Text resultText;

    // How often each symbol comes up, in the same order as the Symbols list on each reel:
    // 0 = 7, 1 = cherries, 2 = bell, 3 = BAR.
    // All 1s means every symbol is equally likely (1 in 16 chance of a win).
    // Higher numbers make that symbol more common.
    [SerializeField] private int[] symbolWeights = { 1, 1, 1, 1 };

    // How long all reels spin before the first one stops
    [SerializeField] private float timeBeforeFirstStop = 1f;

    // Time between one reel stopping and the next one starting to stop
    [SerializeField] private float delayBetweenStops = 0.5f;

    private bool isBusy = false;

    // Called by the Spin button
    public void Spin()
    {
        if (isBusy) return;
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

        // Read what is actually on screen, so the result matches what the player sees
        string[] visibleNames = new string[reels.Length];
        for (int i = 0; i < reels.Length; i++)
        {
            visibleNames[i] = reels[i].GetVisibleSymbolName();
        }

        CheckWin(visibleNames);
        isBusy = false;
    }

    // Picks a symbol index at random, where a symbol with weight 4 is four times as likely as one with weight 1
    private int PickWeightedIndex()
    {
        int totalWeight = 0;
        foreach (int weight in symbolWeights)
        {
            totalWeight += weight;
        }

        // Pick a random number from 0 up to the total, then find which symbol it lands on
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

    // A win is when every reel shows the same picture
    private void CheckWin(string[] names)
    {
        for (int i = 1; i < names.Length; i++)
        {
            if (names[i] != names[0])
            {
                resultText.text = "No win, try again";
                Debug.Log("No win: " + string.Join(", ", names));
                return;
            }
        }

        resultText.text = "WIN!";
        Debug.Log("WIN! All reels show " + names[0]);
    }
}