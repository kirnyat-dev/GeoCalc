namespace GeoCalc
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                FigureStorage storage = new FigureStorage(10);
                bool running = true;

                while (running)
                {
                    ShowMenu();
                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            AddFigure(storage);
                            break;
                        case "2":
                            ShowAllFigures(storage);
                            break;
                        case "3":
                            CompareFigures(storage);
                            break;
                        case "4":
                            CalculateCost(storage);
                            break;
                        case "5":
                            running = false;
                            break;
                        default:
                            Console.WriteLine("Неверный выбор");
                            break;
                    }

                    Console.WriteLine();
                }
            }

            static void ShowMenu()
            {
                Console.WriteLine("1. Добавить фигуру");
                Console.WriteLine("2. Показать все фигуры");
                Console.WriteLine("3. Сравнить две фигуры");
                Console.WriteLine("4. Посчитать стоимость материалов");
                Console.WriteLine("5. Выход");
                Console.Write("Выберите действие: ");
            }

            static void AddFigure(FigureStorage storage)
            {
                Console.WriteLine("\nТипы фигур:");
                Console.WriteLine("1. Круг");
                Console.WriteLine("2. Прямоугольник");
                Console.WriteLine("3. Треугольник");
                Console.Write("Выберите тип фигуры: ");

                string type = Console.ReadLine();
                Console.Write("Введите название фигуры: ");
                string name = Console.ReadLine();
                Console.Write("Введите цвет фигуры: ");
                string color = Console.ReadLine();

                Figure newFigure = null;

                switch (type)
                {
                    case "1":
                        Console.Write("Введите радиус: ");
                        double radius = double.Parse(Console.ReadLine());
                        newFigure = new Circle(name, color, radius);
                        break;
                    case "2":
                        Console.Write("Введите ширину: ");
                        double width = double.Parse(Console.ReadLine());
                        Console.Write("Введите высоту: ");
                        double height = double.Parse(Console.ReadLine());
                        newFigure = new Rectangle(name, color, width, height);
                        break;
                    case "3":
                        Console.Write("Введите сторону A: ");
                        double a = double.Parse(Console.ReadLine());
                        Console.Write("Введите сторону B: ");
                        double b = double.Parse(Console.ReadLine());
                        Console.Write("Введите сторону C: ");
                        double c = double.Parse(Console.ReadLine());

                        if (a + b > c && a + c > b && b + c > a)
                        {
                            newFigure = new Triangle(name, color, a, b, c);
                        }
                        else
                        {
                            Console.WriteLine("Ошибка, треугольник с такими сторонами не существует");
                            return;
                        }
                        break;
                    default:
                        Console.WriteLine("Неверный тип фигуры");
                        return;
                }

                storage.AddFigure(newFigure);
            }

            static void ShowAllFigures(FigureStorage storage)
            {
                Figure[] figures = storage.GetAll();

                if (figures.Length == 0)
                {
                    Console.WriteLine("\nНет добавленных фигур");
                    return;
                }

                Console.WriteLine("\nСписок фигур");
                for (int i = 0; i < figures.Length; i++)
                {
                    Console.WriteLine($"[{i}] {figures[i].GetInfo()}");
                }
                Console.WriteLine($"\nОбщая площадь всех фигур: {storage.GetTotalArea():F2}");
            }

            static void CompareFigures(FigureStorage storage)
            {
                Figure[] figures = storage.GetAll();

                if (figures.Length < 2)
                {
                    Console.WriteLine("\nНедостаточно фигур для сравнения");
                    return;
                }

                Console.WriteLine("\nВыберите две фигуры для сравнения:");

                for (int i = 0; i < figures.Length; i++)
                {
                    Console.WriteLine($"[{i}] {figures[i].GetInfo()}");
                }

                Console.Write("\nВведите номер первой фигуры: ");
                int index1 = int.Parse(Console.ReadLine());
                Console.Write("Введите номер второй фигуры: ");
                int index2 = int.Parse(Console.ReadLine());

                if (index1 < 0 || index1 >= figures.Length || index2 < 0 || index2 >= figures.Length)
                {
                    Console.WriteLine("Неверные номера фигур");
                    return;
                }

                Figure fig1 = figures[index1];
                Figure fig2 = figures[index2];

                Console.WriteLine($"\nФигура 1: {fig1.GetInfo()}");
                Console.WriteLine($"Фигура 2: {fig2.GetInfo()}");

                if (fig1 > fig2)
                {
                    Console.WriteLine($"\nПервая фигура имеет большую площадь");
                }
                else if (fig1 < fig2)
                {
                    Console.WriteLine($"\nВторая фигура имеет большую площадь");
                }
                else if (fig1 == fig2)
                {
                    Console.WriteLine($"\nПлощади фигур равны");
                }

                Console.WriteLine($"Сумма периметров: {fig1 + fig2:F2}");
            }

            static void CalculateCost(FigureStorage storage)
            {
                Figure[] figures = storage.GetAll();

                if (figures.Length == 0)
                {
                    Console.WriteLine("\nНет добавленных фигур");
                    return;
                }

                Console.Write("\nВведите стоимость материалов за 1 кв.м.: ");
                double price = double.Parse(Console.ReadLine());

                Console.WriteLine("\nСтоимость материалов");

                double totalCost = 0;
                for (int i = 0; i < figures.Length; i++)
                {
                    ICostable costableFigure = (ICostable)figures[i];
                    double cost = costableFigure.CalculateMaterialCost(price);
                    Console.WriteLine($"Фигура {i + 1}: {cost:F2} руб");
                    totalCost += cost;
                }
                Console.WriteLine($"\nОбщая стоимость: {totalCost:F2} руб");
            }
        }
    }
}