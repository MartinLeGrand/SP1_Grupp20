using UnityEngine;


// package that might be sent to the paperui for scoring
public readonly struct BreakdownLine
{
    public readonly string Source;
    public readonly int Amount;
    public readonly string Detail;

    public BreakdownLine(string source, int amount, string detail)
    {
        Source = source;
        Amount = amount;
        Detail = detail;
    }
}
