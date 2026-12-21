using System;

namespace AllaganMarket.Services;

/// <summary>Require two matching reads in the same retainer session before reconciliation.</summary>
internal sealed class StableRead<T>
{
    private T[]? previous;
    private ulong owner;
    private uint gil;

    public void Reset() => this.previous = null;

    public bool Confirm(ulong id, uint balance, T[] items)
    {
        if (id != 0 && this.previous != null && this.owner == id && this.gil == balance &&
            this.previous.AsSpan().SequenceEqual(items))
        {
            this.Reset();
            return true;
        }

        this.owner = id;
        this.gil = balance;
        this.previous = items;
        return false;
    }
}
