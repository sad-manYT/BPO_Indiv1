using System;

namespace Task1_Point
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding =
                System.Text.Encoding.UTF8;

            Console.WriteLine(
                "=== Работа с точками ===\n");

            Console.WriteLine(
                "Введите координаты первой точки:");

            double x1 = ReadDouble("X1: ");
            double y1 = ReadDouble("Y1: ");

            Point point1 = new Point(x1, y1);

            Console.WriteLine(
                "\nВведите координаты второй точки:");

            double x2 = ReadDouble("X2: ");
            double y2 = ReadDouble("Y2: ");

            Point point2 = new Point(x2, y2);

            Console.WriteLine(
                "\nПервая точка:");
            Console.WriteLine(point1);

            Console.WriteLine(
                "Вторая точка:");
            Console.WriteLine(point2);

            Console.WriteLine(
                "\nВведите смещение первой точки:");

            double deltaX =
                ReadDouble("Смещение по X: ");

            double deltaY =
                ReadDouble("Смещение по Y: ");

            point1.MoveX(deltaX);
            point1.MoveY(deltaY);

            Console.WriteLine(
                "\nПервая точка " +
                "после перемещения:");

            Console.WriteLine(point1);

            double distanceToOrigin =
                point1.DistanceToOrigin();

            Console.WriteLine(
                $"\nРасстояние " +
                $"до начала координат: " +
                $"{distanceToOrigin:F2}");

            double distanceBetweenPoints =
                point1.DistanceTo(point2);

            Console.WriteLine(
                $"Расстояние между " +
                $"точками: " +
                $"{distanceBetweenPoints:F2}");

            Console.WriteLine(
                "\nНажмите любую клавишу...");
            Console.ReadKey();
        }

        /// <summary>
        /// Считывает число с клавиатуры
        /// с проверкой корректности ввода.
        /// </summary>
        /// <param name="message">
        /// Сообщение пользователю.
        /// </param>
        /// <returns>
        /// Введенное число.
        /// </returns>
        private static double ReadDouble(
            string message)
        {
            double value;
            bool isCorrectInput;

            do
            {
                Console.Write(message);

                isCorrectInput =
                    double.TryParse(
                        Console.ReadLine(),
                        out value);

                if (!isCorrectInput)
                {
                    Console.WriteLine(
                        "Ошибка ввода. " +
                        "Введите число.");
                }

            } while (!isCorrectInput);

            return value;
        }
    }
}