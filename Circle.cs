using System;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
namespace Task2
{
    public class Circle
    {
        private int _x;
        private int _y;
        private double _radius;
        public Circle()
        {
            _x = 0;
            _y = 0;
            _radius = 1.0;
        }
        public Circle(int x, int y, double radius)
        {
            X = x;      
            Y = y;
             if (radius <= 0)
                throw new ArgumentException("Радиус должен быть положительным числом");
            Radius = radius;
        }
         public Circle(Circle other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));
                
            _x = other._x;
            _y = other._y;
            _radius = other._radius;
        }
        public int X
        {
            get { return _x; }
            set { _x = value; }
        }
        public int Y
        {
            get { return _y; }
            set { _y = value; }
        }
         public double Radius
        {
            get { return _radius; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Радиус должен быть положительным числом");
                _radius = value;
            }
        }
        public override string ToString()
        {
            return $"Circle(X:{_x}, Y:{_y}, R:{_radius:F1})";
        }

    }

}