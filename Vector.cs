using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Lesson_4C
{
    internal class Vector
    {
        private double X { get; set; }
        private double Y { get; set; }

        public Vector(){ }

        public Vector(double x,double y) { X = x; Y = y; }

        public void PrintVector()
        {
            Console.WriteLine($"{X},{Y}");
        }

        public static Vector operator-(Vector v)
        {
            return new Vector() { X = -v.X, Y = -v.Y };
        }

        public static Vector operator +(Vector left,Vector right)
        {
            return new Vector()
            {
                X = left.X + right.X,
                Y = left.Y + right.Y
            };

        }

        public static Vector operator*(Vector v,double sca)
        {
            return new Vector()
            {
                X = v.X * sca,
                Y = v.Y * sca
            };
        }

        public static Vector operator *(double sca, Vector v)
        {
            return v * sca;
        }

        public static bool operator ==(Vector left,Vector right)
        {
            return (left.X == right.X && left.Y == right.Y);
        }

        public static bool operator !=(Vector left, Vector right)
        {
            return (left.X != right.X || left.Y != right.Y);
        }

        public static explicit operator double(Vector v)
        {
            return Math.Sqrt(v.X * v.X + v.Y * v.Y);
        }

        public static implicit operator Vector(double v)
        {
            return new Vector { X = v, Y = v };
        }

        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }
}
