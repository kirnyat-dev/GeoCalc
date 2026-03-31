using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeoCalc
{
    public class FigureStorage
    {
        private Figure[] _figures;
        private int _count;

        public FigureStorage(int size = 10)
        {
            _figures = new Figure[size];
            _count = 0;
        }
        public void AddFigure(Figure f)
        {
            if (_count < _figures.Length)
            {
                _figures[_count] = f;
                _count++;
                Console.WriteLine($"Фигура {f.Name} добавлена");
            }
            else
            {
                Console.WriteLine("Ошибка, Хранилище заполнено");
            }
        }
        public Figure[] GetAll()
        {
            Figure[] result = new Figure[_count];
            for (int i = 0; i < _count; i++)
            {
                result[i] = _figures[i];
            }
            return result;
        }
        public double GetTotalArea()
        {
            double total = 0;
            for (int i = 0; i < _count; i++)
            {
                total += _figures[i].GetArea();
            }
            return total;
        }
    }
}