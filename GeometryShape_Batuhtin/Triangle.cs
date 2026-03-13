using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryShape_Batuhtin
{
    public class Triangle: Shape
    {
        public double SideA { get; }
        public double SideB { get; }
        public double SideC { get; }


        public Triangle(double a, double b, double c)
        {
            if (a<=0|| b<=0|| c <= 0) throw new ArgumentException("Стороны должны быть положительными");
            SideA = a;
            SideB = b;
            SideC = c;
        }

        public override double Area()
        {
            double p = Perimeter() / 2;
            return Math.Sqrt(p * (p - SideA) * (p - SideB) * (p * SideC));
        }

        public override double Perimeter()
        {
            return SideA + SideB + SideC;
        }

        public override string ToString()
        {
            return $"Triangle: A={SideA}, B={SideB}, C={SideC}";
        }
    }
}
