Point my_point1 = new Point(0, 0);
Point my_point2 = new Point(0, 3);
Point my_point3 = new Point(4, 0);
Point my_point4 = new Point(4, 3);
Figure my_figure1 = new Figure(my_point1, my_point2, my_point3);
Console.WriteLine("Name: {0}, Perimeter: {1}", my_figure1.figureName, my_figure1.PerimeterCalculator());
Figure my_figure2 = new Figure(my_point1, my_point2, my_point4, my_point3);
Console.WriteLine("Name: {0}, Perimeter: {1}", my_figure2.figureName, my_figure2.PerimeterCalculator());
public class Point
{
    int x, y;
    public int getX { get => x; }
    public int getY { get => y; }
    public Point(int x, int y)
    {
        this.x = x;
        this.y = y;
    }
}
public class Figure
{
    Point point1, point2, point3, point4, point5;
    public string figureName { get; set; }
    public Figure(Point point1, Point point2, Point point3)
    {
        this.point1 = point1;
        this.point2 = point2;
        this.point3 = point3;
        figureName = "Triangle";
    }
    public Figure(Point point1, Point point2, Point point3, Point point4) : this(point1, point2, point3)
    {
        this.point4 = point4;
        figureName = "Square";
    }
    public Figure(Point point1, Point point2, Point point3, Point point4, Point point5) : this(point1, point2, point3, point4)
    {
        this.point5 = point5;
        figureName = "Penthagon";
    }
    public double LengthSide(Point A, Point B) {
        return Math.Sqrt(Math.Pow(A.getX - B.getX, 2) + Math.Pow(A.getY - B.getY, 2));
    }
    public double PerimeterCalculator()
    {
        double sum = 0;
        sum += LengthSide(point1, point2);
        sum += LengthSide(point2, point3);
        if (figureName == "Triangle")
        {
            sum += LengthSide(point3, point1);
        } else if (figureName == "Square")
        {
            sum += LengthSide(point3, point4);
            sum += LengthSide(point4, point1);
        } else
        {
            sum += LengthSide(point3, point4);
            sum += LengthSide(point4, point5);
            sum += LengthSide(point5, point1);
        }
        return sum;
    }
}