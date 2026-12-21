using System.Collections.Generic;
using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.Enumerable.Document.Tests;

public sealed class EnumerableDocumentsExtensionTests : UnitTest
{
    [Test]
    public async System.Threading.Tasks.Task SetProjectionAndLookupPreserveIds()
    {
        var items = new HashSet<TestDocument> { new() { Id = "p:one" }, new() { Id = "p:two" } };
        await Assert.That(items.ContainsId("p:two")).IsTrue();
        await Assert.That(items.ContainsId("P:two")).IsFalse();
        await Assert.That(string.Join(",", items.ToIds())).IsEqualTo("p:one,p:two");
    }

    [Test]
    public void Queue_and_stack_preserve_enumeration_order()
    {
        var items = new[] { new TestDocument { Id = "a" }, new TestDocument { Id = "b" } };
        var queue = new Queue<TestDocument>(items);
        var stack = new Stack<TestDocument>(items);
        if (queue.ToIds()[0] != "a" || stack.ToIds()[0] != "b" || !queue.ContainsId("b") || !stack.ContainsId("a") || stack.ContainsId("B"))
            throw new System.InvalidOperationException("Unexpected order or ID comparison.");
    }
}
