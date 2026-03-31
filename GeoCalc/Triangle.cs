using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeoCalc
{
    public class Triangle : Figure, ICostable
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }

        public Triangle(string name, string color, double a, double b, double c) : base(name, color)
        {
            A = a;
            B = b;
            C = c;
        }

        public override double GetArea()
        {
            double p = (A + B + C) / 2;
            return Math.Sqrt(p * (p - A) * (p - B) * (p - C));
        }

        public override double GetPerimeter()
        {
            return A + B + C;
        }

        public override string GetInfo()
        {
            return $"{base.GetInfo()} | Стороны: {A:F2}, {B:F2}, {C:F2}";
        }

        public double CalculateMaterialCost(double pricePerUnit)
        {
            return GetArea() * pricePerUnit;
        }
    }
}