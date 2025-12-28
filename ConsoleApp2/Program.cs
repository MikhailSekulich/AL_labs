double a = Convert.ToDouble(Console.ReadLine());
double b = Convert.ToDouble(Console.ReadLine());
Rectangle my_rectangle = new Rectangle(a, b);
Console.WriteLine("Area: {0}, Perimeter: {1}", my_rectangle.Area, my_rectangle.Perimeter);
public class Rectangle
{
    #region Поля
    double sideA, sideB;
    #endregion
    #region Конструктор
    public Rectangle(double sideA, double sideB)
    {
        this.sideA = sideA;
        this.sideB = sideB;
    }
    #endregion
    #region Методы
    private double CalculateArea()
    {
        return sideA * sideB;
    }
    private double CalculatePerimeter()
    {
        return (sideA + sideB) * 2;
    }
    #endregion
    #region Свойства
    public double Area { get => CalculateArea(); }
    public double Perimeter { get => CalculatePerimeter(); }
    #endregion
}
