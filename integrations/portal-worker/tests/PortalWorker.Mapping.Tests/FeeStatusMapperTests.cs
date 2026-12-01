using PortalWorker.Mapping;

namespace PortalWorker.Mapping.Tests;

public class FeeStatusMapperTests
{
    [Theory]
    [InlineData("Home", 121620000)]
    [InlineData("International", 121620001)]
    public void Maps_known_fee_status_to_option_value(string feeStatus, int expected)
    {
        var result = FeeStatusMapper.ToOptionValue(feeStatus);
        
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("Overseas")]
    [InlineData("")]
    [InlineData("home")]
    public void Rejects_unknown_fee_status(string feeStatus)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => FeeStatusMapper.ToOptionValue(feeStatus));
    }
}


