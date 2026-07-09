using System;
using System.Collections.Generic;
using System.Text;

namespace IShape
{
    internal class Square : IShape
    {
        public int SideLength { get; set; }

        public Square(int sideLength)
        {
            SideLength = sideLength;
        }

        public override string ToString() => "Квадрат зі стороною " + SideLength;
        public double CalculateArea() => SideLength * SideLength;
        public double CalculatePerimeter() => 4 * SideLength;
    }
}
