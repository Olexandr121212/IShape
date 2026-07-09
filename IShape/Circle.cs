using System;
using System.Collections.Generic;
using System.Text;

namespace IShape
{
    internal class Circle : IShape
    {
        public int Radius { get; set; }

        public Circle(int radius)
        {
            Radius = radius;
        }

        public override string ToString() => "Коло з радіусом " + Radius;
        public double CalculateArea() => Math.PI * Radius * Radius;
        public double CalculatePerimeter() => 2 * Math.PI * Radius;
    }
}
