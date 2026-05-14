using System;

namespace Task1_Point
{
    /// <summary>
    /// Представляет точку на декартовой плоскости.
    /// </summary>
    public class Point
    {
        /// <summary>
        /// Получает или задает координату X.
        /// </summary>
        public double X { get; set; }

        /// <summary>
        /// Получает или задает координату Y.
        /// </summary>
        public double Y { get; set; }

        /// <summary>
        /// Инициализирует новый экземпляр класса Point.
        /// </summary>
        public Point()
        {
            X = 0;
            Y = 0;
        }

        /// <summary>
        /// Инициализирует новый экземпляр класса Point
        /// с заданными координатами.
        /// </summary>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        public Point(double x, double y)
        {
            X = x;
            Y = y;
        }

        /// <summary>
        /// Перемещает точку по оси X.
        /// </summary>
        /// <param name="deltaX">
        /// Величина смещения.
        /// </param>
        public void MoveX(double deltaX)
        {
            X += deltaX;
        }

        /// <summary>
        /// Перемещает точку по оси Y.
        /// </summary>
        /// <param name="deltaY">
        /// Величина смещения.
        /// </param>
        public void MoveY(double deltaY)
        {
            Y += deltaY;
        }

        /// <summary>
        /// Вычисляет расстояние
        /// от точки до начала координат.
        /// </summary>
        /// <returns>
        /// Расстояние до точки (0,0).
        /// </returns>
        public double DistanceToOrigin()
        {
            return Math.Sqrt(X * X + Y * Y);
        }

        /// <summary>
        /// Вычисляет расстояние
        /// между двумя точками.
        /// </summary>
        /// <param name="otherPoint">
        /// Другая точка.
        /// </param>
        /// <returns>
        /// Расстояние между точками.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Возникает, если точка не задана.
        /// </exception>
        public double DistanceTo(Point otherPoint)
        {
            if (otherPoint == null)
            {
                throw new ArgumentNullException(
                    nameof(otherPoint),
                    "Точка не может быть null."
                );
            }

            double deltaX = otherPoint.X - X;
            double deltaY = otherPoint.Y - Y;

            return Math.Sqrt(
                deltaX * deltaX +
                deltaY * deltaY
            );
        }

        /// <summary>
        /// Возвращает строковое
        /// представление точки.
        /// </summary>
        /// <returns>
        /// Координаты точки.
        /// </returns>
        public override string ToString()
        {
            return $"Point(X = {X}, Y = {Y})";
        }
    }
}