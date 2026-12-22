namespace HeapCare.Caching.Abstractions;

/// <summary>
/// Builds hospital- and epoch-isolated cache keys for multi-tenant, multi-hospital
/// workloads without wildcard key scans.
/// </summary>
public static class TenantHospitalCacheKeyBuilder
{
    public static string ForHospital(Guid tenantId, Guid hospitalId, string area, string key, long epoch = 0)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID cannot be empty.", nameof(tenantId));
        if (hospitalId == Guid.Empty)
            throw new ArgumentException("Hospital ID cannot be empty.", nameof(hospitalId));
        ArgumentException.ThrowIfNullOrWhiteSpace(area);
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        if (epoch < 0)
            throw new ArgumentOutOfRangeException(nameof(epoch), "Epoch cannot be negative.");

        return CacheKeyBuilder.ForTenant(tenantId, $"hosp:{hospitalId:N}:{area.Trim()}:v{epoch}:{key.Trim()}");
    }

    public static string EpochCounterKey(Guid tenantId, Guid hospitalId, string area)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID cannot be empty.", nameof(tenantId));
        if (hospitalId == Guid.Empty)
            throw new ArgumentException("Hospital ID cannot be empty.", nameof(hospitalId));
        ArgumentException.ThrowIfNullOrWhiteSpace(area);

        return CacheKeyBuilder.ForTenant(tenantId, $"epoch:{hospitalId:N}:{area.Trim()}");
    }
}
