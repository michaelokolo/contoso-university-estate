namespace PortalWorker.Mapping;

public static class FeeStatusMapper
{
    public static int ToOptionValue(string feeStatus) => feeStatus switch
    {
        "Home" => 121620000,
        "International" => 121620001,
        _ => throw new ArgumentOutOfRangeException(
            nameof(feeStatus), feeStatus, "Unmapped fee status")
    };
}
