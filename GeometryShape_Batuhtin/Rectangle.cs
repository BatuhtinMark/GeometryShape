using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryShape_Batuhtin
{
    public class Rectangle: Shape
    {
        public double Width { get; }
        public double Height { get; }

        public Rectangle(double a, double b)
        {
            if (a <= 0 || b <= 0) throw new ArgumentException("Стороны должны быть положительными");
            Width = a;
            Height = b;
        }

        public override double Area()
        {
            return Width * Height;
        }

        public override double Perimeter()
        {
            return 2 * (Width + Height);    
        }

        public override string ToString()
        {
            return $"Rectangle: A={Width}, B={Height}";
        }
    }
}
