using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _20260513_InheritanceDemo
{
    public abstract class Figure2D
    {
        //private int _x;
        //private int _y;

        protected int _x;
        protected int _y;

        public Figure2D(int x, int y)
        {
            _x = x;
            _y = y;
        }

        public int GetX()
        {
            return _x;
        }

        public int GetY()
        {
            return _y;
        }

        public virtual void Move(int dx, int dy)
        {
            _x += dx;
            _y += dy;
        }

        public abstract void Scale(double delta);
    }
}