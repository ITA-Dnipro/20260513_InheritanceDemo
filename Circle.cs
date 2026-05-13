using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _20260513_InheritanceDemo
{
    public /*sealed*/ class Circle : Figure2D
    {
        private int _radius;

        public Circle(int x, int y, int radius)
            : base(x, y)    // call the constructor of the base class
        {
            _radius = radius;
        }

        public int GetRadius()
        {
            return _radius;
        }

        public sealed override void Scale(double delta)
        {
            _radius = (int)(_radius * delta);
        }
    }
}