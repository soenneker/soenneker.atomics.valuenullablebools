using System.Threading;
using System.Threading.Tasks;
using Soenneker.Tests.Unit;

namespace Soenneker.Atomics.ValueNullableBools.Tests;

public sealed class ValueAtomicBoolTests : UnitTest
{
    [Test]
    public async Task Concurrent_publication_has_one_winner_until_reset()
    {
        var flag = new ValueAtomicNullableBool();
        int winners = 0;
        Parallel.For(0, 1024, i =>
        {
            if (flag.TrySet((i & 1) == 0))
                Interlocked.Increment(ref winners);
        });

        await Assert.That(winners).IsEqualTo(1);
        bool published = flag.GetValueOrFalse();
        await Assert.That(flag.TrySet(!published)).IsFalse();
        await Assert.That(flag.GetValueOrFalse()).IsEqualTo(published);
        flag.Reset();
        await Assert.That(flag.TrySet(!published)).IsTrue();
        await Assert.That(flag.GetValueOrFalse()).IsEqualTo(!published);
    }
}
