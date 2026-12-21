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
}
