using System;
using System.Diagnostics;
using System.Threading;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Wrapper;

/// <summary>
/// The arguments of a native call must not be finalized while the call is running, even if nobody else references them.
/// </summary>
/// <remarks>
/// If this fails, the heap is corrupted, so the whole test process may crash or hang.
/// </remarks>
[TestFixture]
public class OcctArgumentLifetimeTests
{
    [Test]
    public void ShortCall()
    {
        var shape = TestGeomGenerator.CreateBox().GetBRep();
        var trsf = new Trsf(new Vec(1, 2, 3));

        _RunWithForcedCollections(() => !shape.Moved(new TopLoc_Location(trsf)).IsNull());
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LongCall()
    {
        const int count = 20000;
        var shape = TestGeomGenerator.CreateBox().GetBRep();
        var source = new TopTools_ListOfShape();
        for (var i = 0; i < count; i++)
        {
            source.Append(shape);
        }

        // Assign returns a copy, which is only referenced by the outer call while that copies it again
        _RunWithForcedCollections(() =>
        {
            var target = new TopTools_ListOfShape();
            target.Assign(new TopTools_ListOfShape().Assign(source));
            return target.Size() == count && target.ToList().TrueForAll(s => s.IsSame(shape));
        });
    }

    //--------------------------------------------------------------------------------------------------

    static void _RunWithForcedCollections(Func<bool> action)
    {
        // Code which is not optimized keeps the arguments alive itself. The runtime optimizes
        // methods in the background, after they have been called at least 30 times.
        for (var i = 0; i < 100; i++)
        {
            action();
        }
        Thread.Sleep(500);

        var stop = false;
        var collector = new Thread(() =>
        {
            for (var i = 0; !Volatile.Read(ref stop); i++)
            {
                // Objects which survived the last collection are in generation 1
                GC.Collect(i % 2);
                GC.WaitForPendingFinalizers();
            }
        });
        collector.Start();

        try
        {
            var watch = Stopwatch.StartNew();
            while (watch.ElapsedMilliseconds < 2000)
            {
                Assert.That(action(), Is.True);
            }
        }
        finally
        {
            Volatile.Write(ref stop, true);
            collector.Join();
        }
    }
}
