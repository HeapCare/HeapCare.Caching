using HeapCare.Caching.Abstractions;
using Xunit;

namespace HeapCare.Caching.Tests;

public sealed class TenantHospitalCacheKeyBuilderTests
{
    [Fact]
    public void ForHospital_IsolatesTenantHospitalAndEpoch()
    {
        var t1 = Guid.NewGuid();
        var t2 = Guid.NewGuid();
        var h1 = Guid.NewGuid();
        var h2 = Guid.NewGuid();

        var k1 = TenantHospitalCacheKeyBuilder.ForHospital(t1, h1, "beds", "occupancy", epoch: 1);
        var k1v2 = TenantHospitalCacheKeyBuilder.ForHospital(t1, h1, "beds", "occupancy", epoch: 2);
        var k2 = TenantHospitalCacheKeyBuilder.ForHospital(t1, h2, "beds", "occupancy", epoch: 1);
        var k3 = TenantHospitalCacheKeyBuilder.ForHospital(t2, h1, "beds", "occupancy", epoch: 1);

        Assert.NotEqual(k1, k1v2);
        Assert.NotEqual(k1, k2);
        Assert.NotEqual(k1, k3);
        Assert.StartsWith($"tenant:{t1:N}:hosp:{h1:N}:beds:v1:", k1, StringComparison.Ordinal);
    }

    [Fact]
    public void ForHospital_RejectsEmptyTenantOrHospital()
    {
        Assert.Throws<ArgumentException>(() =>
            TenantHospitalCacheKeyBuilder.ForHospital(Guid.Empty, Guid.NewGuid(), "beds", "k"));
        Assert.Throws<ArgumentException>(() =>
            TenantHospitalCacheKeyBuilder.ForHospital(Guid.NewGuid(), Guid.Empty, "beds", "k"));
    }
}
