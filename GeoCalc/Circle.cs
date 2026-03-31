using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeoCalc
{
    public class Circle : Figure, ICostable
    {
        private const double PI = 3.14;

        public double Radius { get; set; }

        public Circle(string name, string color, double radius) : base(name, color)
        {
            this.Radius = radius;
        }

        public override double GetArea()
        {
            return PI * Radius * Radius;
        }

        public override double GetPerimeter()
        {
            return 2 * PI * Radius;
        }

        public override string GetInfo()
        {
            return $"{base.GetInfo()}, радиус: {Radius:F2}";
        }
        public double CalculateMaterialCost(double pricePerUnit)
        {
            return GetArea() * pricePerUnit;
        }
    }
}