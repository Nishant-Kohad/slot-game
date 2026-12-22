using System.Collections;
using UnityEngine;

public class SlotMachine : MonoBehaviour
{
    // The three reels, in order: Reel1, Reel2, Reel3
    [SerializeField] private ReelController[] reels;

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

        // Decide every reel's result first, using RNG
        int[] indices = new int[reels.Length];
        for (int i = 0; i < reels.Length; i++)
        {
            indices[i] = Random.Range(0, reels[i].SymbolCount);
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
                Debug.Log("No win: " + string.Join(", ", names));
                return;
            }
        }
        Debug.Log("WIN! All reels show " + names[0]);
    }
}