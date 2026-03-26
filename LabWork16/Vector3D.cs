using System;

namespace Lab16Vectors
{
    public class Vector3D
    {
        // Координати початку
        public double X1 { get; set; }
        public double Y1 { get; set; }
        public double Z1 { get; set; }

        // Координати кінця
        public double X2 { get; set; }
        public double Y2 { get; set; }
        public double Z2 { get; set; }

        // Статичний лічильник об'єктів
        public static int ObjectsCount { get; private set; }

        static Vector3D()
        {
            ObjectsCount = 0;
        }

        // 1. Конструктор без параметрів
        public Vector3D()
        {
            X1 = Y1 = Z1 = 0;
            X2 = Y2 = Z2 = 0;
            ObjectsCount++;
        }

        // 2. Конструктор з параметрами double
        public Vector3D(double x1, double y1, double z1, double x2, double y2, double z2)
        {
            X1 = x1;
            Y1 = y1;
            Z1 = z1;
            X2 = x2;
            Y2 = y2;
            Z2 = z2;
            ObjectsCount++;
        }

        // 3. Конструктор з параметрами int
        public Vector3D(int x1, int y1, int z1, int x2, int y2, int z2)
        {
            X1 = x1;
            Y1 = y1;
            Z1 = z1;
            X2 = x2;
            Y2 = y2;
            Z2 = z2;
            ObjectsCount++;
        }

        // Координати самого вектора
        public double DX => X2 - X1;
        public double DY => Y2 - Y1;
        public double DZ => Z2 - Z1;

        // Довжина вектора
        public double Length()
        {
            return Math.Sqrt(DX * DX + DY * DY + DZ * DZ);
        }

        // Перевантажений метод довжини
        public static double Length(Vector3D v)
        {
            return v.Length();
        }

        // Додавання векторів
        public Vector3D Add(Vector3D other)
        {
            return new Vector3D(0, 0, 0,
                this.DX + other.DX,
                this.DY + other.DY,
                this.DZ + other.DZ);
        }

        // Віднімання векторів
        public Vector3D Subtract(Vector3D other)
        {
            return new Vector3D(0, 0, 0,
                this.DX - other.DX,
                this.DY - other.DY,
                this.DZ - other.DZ);
        }

        // Скалярний добуток
        public double DotProduct(Vector3D other)
        {
            return this.DX * other.DX + this.DY * other.DY + this.DZ * other.DZ;
        }

        // Перевантажений метод скалярного добутку
        public static double DotProduct(Vector3D a, Vector3D b)
        {
            return a.DotProduct(b);
        }

        // Косинус кута між векторами
        public double CosAngle(Vector3D other)
        {
            double len1 = this.Length();
            double len2 = other.Length();

            if (len1 == 0 || len2 == 0)
                return 0;

            return this.DotProduct(other) / (len1 * len2);
        }

        // Перевантаження операторів
        public static Vector3D operator +(Vector3D a, Vector3D b)
        {
            return a.Add(b);
        }

        public static Vector3D operator -(Vector3D a, Vector3D b)
        {
            return a.Subtract(b);
        }

        public override string ToString()
        {
            return $"({DX}; {DY}; {DZ})";
        }
    }
}