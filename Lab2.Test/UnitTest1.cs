namespace Lab2.Test;

using System.Diagnostics;
using System.Xml.Linq;
using Xunit;
public class UnitTest1
{
    [Fact]
    public void Test1()
    {
        //Zad2.7
        //var fruit = new Fruit { Name = "Apple" };
        //var result = fruit.ToString();
        //Assert.StartsWith("Fruit", result);

        //Zad2.8
        var fruit = Fruit.Create();
        var x = fruit.ToString();
        Assert.Contains( "Fruit: Name=" + fruit.Name + ", IsSweet=" + fruit.IsSweet + ", Price=" + fruit.Price.ToString("f2") + " zł, USD=" + Fruit.FormatUsdPrice(fruit.Price) + " .", x);
    }

    [Fact]
    public void Create(){
        List<String> list = new List<String>();

        for (int i = 0; i<20; i++){
            list.Add(Fruit.Create().Name);
        }

        Assert.True(list.Count() != list.Distinct().Count());
    }
}