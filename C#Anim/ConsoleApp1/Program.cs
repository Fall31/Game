using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;

class Program
{
    struct Vec3
    {
        public double X, Y, Z;
        public Vec3(double x, double y, double z) { X = x; Y = y; Z = z; }
    }

    static void Main()
    {
        string path = "personaje.obj";
        var vertices = new List<Vec3>();

        foreach (var line in File.ReadAllLines(path))
        {
            if (line.StartsWith("v "))
            {
                var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                double x = double.Parse(parts[1], CultureInfo.InvariantCulture);
                double y = double.Parse(parts[2], CultureInfo.InvariantCulture);
                double z = double.Parse(parts[3], CultureInfo.InvariantCulture);
                vertices.Add(new Vec3(x, y, z));
            }
        }

        double angle = 0;
        while (true)
        {
            Console.Clear();
            var rotated = vertices.Select(v => RotateY(v, angle)).ToList();

            foreach (var v in rotated)
            {
                double dist = 2;
                double z = v.Z + dist;
                double factor = 1 / z;
                int x2d = (int)(v.X * factor * 20 + Console.WindowWidth / 2);
                int y2d = (int)(v.Y * factor * 20 + Console.WindowHeight / 2);

                if (x2d >= 0 && x2d < Console.WindowWidth &&
                    y2d >= 0 && y2d < Console.WindowHeight)
                {
                    Console.SetCursorPosition(x2d, y2d);
                    Console.Write('*');
                }
            }

            angle += 0.05;
            Thread.Sleep(50);
        }
    }

    static Vec3 RotateY(Vec3 v, double angle)
    {
        double cosA = Math.Cos(angle);
        double sinA = Math.Sin(angle);
        double x = v.X * cosA - v.Z * sinA;
        double z = v.X * sinA + v.Z * cosA;
        return new Vec3(x, v.Y, z);
    }
}
