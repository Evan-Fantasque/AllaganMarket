using System;
using AllaganMarket.Services;

const uint full = (1u << 20) - 1;
const uint sparse = (1u << 19) | 1u;
Check("no active retainer", false, 0, 0, 0, 0, 0, null);
Check("different owner", false, 1, 2, 2, sparse, sparse, sparse);
Check("empty", true, 2, 2, 0, 0, 0, 0);
Check("empty menu with pending items", false, 2, 2, 2, 0, 0, 0);
Check("empty inventory but populated list", false, 2, 2, 0, 0, 0, 1);
Check("waiting for prices", false, 2, 2, 2, sparse, 1, sparse);
Check("sparse inventory", true, 2, 2, 2, sparse, sparse, null);
Check("partially loaded", false, 2, 2, 3, sparse, sparse, null);
Check("sell list not loaded", false, 2, 2, 2, sparse, sparse, 0);
Check("wrong slots", false, 2, 2, 2, sparse, sparse, 3);
Check("updated list precedes summary", true, 2, 2, 1, sparse, sparse, sparse);
Check("full", true, 2, 2, 20, full, full, full);
Check("overflow", false, 2, 2, 1, full + 1, full + 1, full + 1);

var gate = new StableRead<int>();
if (gate.Confirm(1, 10, [1]) || gate.Confirm(2, 10, [1]) || gate.Confirm(2, 20, [1])
    || gate.Confirm(2, 20, [2]) || !gate.Confirm(2, 20, [2]))
{
    throw new InvalidOperationException("Retainer, balance or slot changed during loading.");
}

Console.WriteLine("PASS require stable owner, gil and contents");
gate.Confirm(2, 20, []);
gate.Reset();
if (gate.Confirm(2, 20, []) || !gate.Confirm(2, 20, []))
{
    throw new InvalidOperationException("Interrupted snapshot crossed a session boundary.");
}

Console.WriteLine("PASS interrupted empty snapshot");

static void Check(string name, bool expected, ulong session, ulong active, int count, uint used, uint priced, uint? listed)
{
    if (MarketSnapshot.IsComplete(session, active, count, used, priced, listed) != expected)
    {
        throw new InvalidOperationException(name);
    }

    Console.WriteLine("PASS " + name);
}
