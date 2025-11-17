using Animals;

Animal my_cow = new Cow("Russia", "Burenka");
Animal my_lion = new Lion("Sahara", "Leo");
Animal my_pig = new Pig("Poland", "Zuzanna");

my_cow.SayHello();
my_lion.SayHello();
my_pig.SayHello();

var (a, b, c, d) = my_cow;
Console.WriteLine(a + "\t" + b + "\t" + c + "\t" + d);

switch (my_lion.GetFavouriteFood())
{
    case eFavoriteFood.Plants:
        Console.WriteLine("Lions eat plants!");
        break;
    case eFavoriteFood.Meat:
        Console.WriteLine("Lions eat meat!");
        break;
    case eFavoriteFood.Everything:
        Console.WriteLine("Lions eat everything!");
        break;
}

foreach (Attribute attr in typeof(Pig).GetCustomAttributes(false))
{
    if (attr is CommentAttribute commentAttribute)
    {
        Console.WriteLine(commentAttribute.Comment);
    }
}