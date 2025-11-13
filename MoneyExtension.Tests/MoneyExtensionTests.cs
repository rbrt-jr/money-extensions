namespace MoneyExtension.Tests;
[TestClass]
public class MoneyExtensionTests
{
    [TestMethod]
    public void ShouldConvertDecimalToInt()
    {
        decimal value = 326.15M;

        var cents = value.ToCents();
        
        Assert.AreEqual(32615, cents);
    }
}