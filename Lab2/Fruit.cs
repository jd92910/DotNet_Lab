using System.Globalization;
public class Fruit
{
    public String Name { get; set; }
    public bool IsSweet { get; set; }
    public double Price { get; set; }
    public double UsdPrice => Price / UsdCourse.Current;

    public static Fruit Create()
    {
        Random r = new Random();
        string[] names = new string[] { "Apple", "Banana", "Cherry", "Durian", "Edelberry", "Grape", "Jackfruit" };

        return new Fruit
        {
            Name = names[r.Next(names.Length)],
            IsSweet = r.NextDouble() > 0.5,
            Price = r.NextDouble() * 10
        };
    }
    public override string ToString()
    {
        return "Fruit: Name=" + Name + ", IsSweet=" + IsSweet + ", Price=" + Price.ToString("f2") + " zł, USD=" + FormatUsdPrice(Price) + " .";
    }
    public static string FormatUsdPrice(double price)
    {
        var usc = new CultureInfo("en-us");
        return price.ToString("C2", usc);
    }
}

