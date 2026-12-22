using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReelController : MonoBehaviour
{
    // The symbols on this reel, in order: Symbol, Symbol_Above, Symbol_Below, Symbol_Extra
    [SerializeField] private List<RectTransform> symbols = new List<RectTransform>();

    // How fast the symbols move, in pixels per second
    [SerializeField] private float spinSpeed = 1500f;

    // The distance between two neighbouring symbols, in pixels
    [SerializeField] private float symbolSpacing = 100f;

    // Extra full loops before stopping, so the reel looks like it is slowing down
    [SerializeField] private int extraLoops = 2;

    private bool isSpinning = false;     // true while the reel is moving
    private bool isStopping = false;     // true while the reel is heading to its target
    private float distanceToStop = 0f;   // how far the reel still has to move before it stops

    // Read by the SlotMachine script
    public int SymbolCount => symbols.Count;
    public bool IsSpinning => isSpinning;

    // Total height of one full loop of the strip
    private float StripHeight => symbols.Count * symbolSpacing;

    // Starts the reel spinning
    public void StartSpin()
    {
        isSpinning = true;
        isStopping = false;
    }

    // Stops the reel so that symbols[symbolIndex] lands in the middle
    public void StopOn(int symbolIndex)
    {
        if (!isSpinning || isStopping) return;

        RectTransform target = symbols[symbolIndex];

        // How far the target must move down to reach the middle (y = 0), within one loop
        float distanceToMiddle = Mathf.Repeat(target.anchoredPosition.y, StripHeight);

        // Add extra loops so the reel spins a bit before it stops
        distanceToStop = distanceToMiddle + extraLoops * StripHeight;
        isStopping = true;
    }

    void Update()
    {
        if (!isSpinning) return;

        float step = spinSpeed * Time.deltaTime;

        if (isStopping)
        {
            // On the last frame, move only the remaining distance so the reel stops exactly on target
            if (distanceToStop <= step)
            {
                step = distanceToStop;
                isSpinning = false;
                isStopping = false;
            }
            distanceToStop -= step;
        }

        MoveSymbols(step);
    }

    // Moves every symbol down by step, and wraps it to the top when it leaves the window
    private void MoveSymbols(float step)
    {
        float wrapBelowY = -1.5f * symbolSpacing;   // -150

        foreach (RectTransform symbol in symbols)
        {
            Vector2 pos = symbol.anchoredPosition;
            pos.y -= step;

            if (pos.y < wrapBelowY)
            {
                pos.y += StripHeight;
            }

            symbol.anchoredPosition = pos;
        }
    }

    // Returns the picture closest to the middle of the window (y = 0), which is what the player sees
    public string GetVisibleSymbolName()
    {
        RectTransform closest = symbols[0];
        float closestDistance = float.MaxValue;

        foreach (RectTransform symbol in symbols)
        {
            float distance = Mathf.Abs(symbol.anchoredPosition.y);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = symbol;
            }
        }

        return closest.GetComponent<Image>().sprite.name;
    }
}