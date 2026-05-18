using Study.LabWork2.Feature.Task1.SubTask1;

namespace Study.LabWork2.UnitTests.Feature.Task1.SubTask1;

[TestFixture]
public sealed class MonitorServiceTests
{
    [Test]
    public void CountPrimes_From1To10000_Returns1229Primes()
    {
        var service = new MonitorService();
        var result = service.CountPrimes(1, 10000, 4);

        Assert.That(result.PrimeCount, Is.EqualTo(1229));
        Assert.That(result.ThreadCount, Is.EqualTo(4));
        Assert.That(result.SynchronizationType, Is.EqualTo("Monitor (lock)"));
        Assert.That(result.ExecutionTime.TotalMilliseconds, Is.GreaterThan(0));
    }

    [Test]
    public void GetVersionName_ReturnsCorrectString()
    {
        var service = new MonitorService();
        Assert.That(service.GetVersionName(), Is.EqualTo("Monitor (lock)"));
    }
}