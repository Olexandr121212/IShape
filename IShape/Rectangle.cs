using System;
using System.Collections.Generic;
using System.Text;

namespace IShape
{
    internal class Rectangle : IShape
    {
        public int Width { get; set; }
        public int Height { get; set; }

        public Rectangle(int width, int height)
        {
            Width = width;
            Height = height;
        }

        public override string ToString() => "Прямокутник зі сторонами " + Width + " та " + Height;
        public double CalculateArea() => Width * Height;
        public double CalculatePerimeter() => 2 * (Width + Height);
    }
}
