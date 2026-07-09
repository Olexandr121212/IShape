namespace IShape
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Circle circle = new Circle(5);
            Console.WriteLine(circle);
            Console.WriteLine($"Площа: {circle.CalculateArea():F2}");
            Console.WriteLine($"Периметр: {circle.CalculatePerimeter():F2}");

            Square square = new Square(7);
            Console.WriteLine(square);
            Console.WriteLine($"Площа: {square.CalculateArea():F2}");
            Console.WriteLine($"Периметр: {square.CalculatePerimeter():F2}");

            Rectangle rectangle = new Rectangle(4, 6);
            Console.WriteLine(rectangle);
            Console.WriteLine($"Площа: {rectangle.CalculateArea():F2}");
            Console.WriteLine($"Периметр: {rectangle.CalculatePerimeter():F2}");
        }
    }
}
