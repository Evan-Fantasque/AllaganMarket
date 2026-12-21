namespace AllaganMarket.Services;

// Keep the readiness checks independent of native pointers so transitions can be tested offline.
internal static class MarketSnapshot
{
    public const int Capacity = 20;

    public static bool IsComplete(
        ulong sessionId, ulong activeId, int expected, uint occupied, uint priced, uint? listed)
    {
        if (sessionId == 0 || sessionId != activeId || (occupied >> Capacity) != 0 || occupied != priced)
        {
            return false;
        }

        // The sell list is more current than the summary after a listing is added or removed.
        return listed.HasValue && occupied != 0
            ? listed.Value == occupied
            : System.Numerics.BitOperations.PopCount(occupied) == expected && (!listed.HasValue || listed.Value == occupied);
    }
}
