using PortalWorker.Mapping;

namespace PortalWorker.Mapping.Tests;

public class EmailNormaliserTests
{
    [Theory]
    [InlineData("jo.smith@gmail.com", "jo.smith@gmail.com")]
    [InlineData("jo.smith@gmail.com ", "jo.smith@gmail.com")]
    [InlineData("JO.SMITH@gmail.com", "jo.smith@gmail.com")]
    [InlineData("siobhan.garcia12@yahoo.co.uk", "siobhan.garcia12@yahoo.co.uk")]
    public void Normalises_valid_email(string input, string expected)
    {
        Assert.Equal(expected, EmailNormaliser.Normalise(input));
    }

    [Theory]
    [InlineData("jo.smithgmail.com")]
    [InlineData("jo,smith@gmail.com")]
    [InlineData("josmith@gmail,com")]
    [InlineData("jo.smith@gmail.com.")]
    [InlineData("")]
    [InlineData("jo@example")]
    public void Rejects_invalid_email(string input)
    {
        Assert.Throws<ArgumentException>(() => EmailNormaliser.Normalise(input));
    }
}
