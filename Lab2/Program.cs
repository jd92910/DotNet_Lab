// See https://aka.ms/new-console-template for more information


//Lab2.1
List<Fruit> fruits = new List<Fruit>();
for (int i = 0; i < 10; i++)
{
    fruits.Add(Fruit.Create());
}
/*
foreach (var fruit in fruits)
{
    Console.WriteLine(fruit.Name);
}*/

//Lab2.2
/*foreach (var fruit in fruits)
{
    Console.WriteLine(fruit.ToString());
}
*/
//Lab2.3
/*var f = fruits.Where(x => x.IsSweet = true).OrderByDescending(x => x.Price);
foreach (var fruit in f)
{
    Console.WriteLine(fruit.ToString());
}
*/
//Lab2.4
UsdCourse.Current = await UsdCourse.GetUsdCourseAsync();
var f = fruits.Where(x => x.IsSweet = true).OrderByDescending(x => x.Price);
foreach (var fruit in fruits)
{
    Console.WriteLine(fruit.ToString());
}