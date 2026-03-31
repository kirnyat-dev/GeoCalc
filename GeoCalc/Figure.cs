using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeoCalc
{
    public abstract class Figure
    {
        public string Color { get; set; }
        public string Name { get; set; }

        public Figure(string name, string color)
        {
            this.Name = name;
            this.Color = color;
        }

        public abstract double GetArea();
        public abstract double GetPerimeter();

        public virtual string GetInfo()
        {
            return $"Фигура: {Name}, цвет: {Color} площадь: {GetArea():F2} периметр: {GetPerimeter():F2}";
        }
        public static bool operator >(Figure a, Figure b)
        {
            return a.GetArea() > b.GetArea();
        }
        public static bool operator <(Figure a, Figure b)
        {
            return a.GetArea() < b.GetArea();
        }
        public static double operator +(Figure a, Figure b)
        {
            return a.GetPerimeter() + b.GetPerimeter();
        }
        public static bool operator ==(Figure a, Figure b)
        {
            if (a == null || b == null)
                return false;

            double diff = a.GetArea() - b.GetArea();
            if (diff < 0)
                diff = -diff;

            return diff < 0.01;
        }
        public static bool operator !=(Figure a, Figure b)
        {
            return !(a == b);
        }
    }
}