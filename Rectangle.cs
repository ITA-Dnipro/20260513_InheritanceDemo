using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _20260513_InheritanceDemo
{
    public class Rectangle : Figure2D /*, IComparamble, ...*/
    {
        private int _x2;
        private int _y2;

        public Rectangle(int x, int y, int x2, int y2)
            : base(x, y)    // call the constructor of the base class
        {
            _x2 = x2;
            _y2 = y2;
        }

        public int X2
        {
            get
            {
                return _x2;
            }
            set 
            {
                // validation: x2 must be greater than x
                _x2 = value; 
            }
        }

        public int Y2
        {
            get
            {
                return _y2;
            }
            set
            {
                _y2 = value;
            }
        }

        public override void Move(int dx, int dy)
        {
            //_x += dx;
            //_y += dy;
            base.Move(dx, dy);   // call the Move method of the base class

            _x2 += dx;
            _y2 += dy;
        }

        public override  void Scale(double delta)
        {
            int width = _x2 - _x;
            int height = _y2 - _y;
            width = (int)(width * delta);
            height = (int)(height * delta);
            _x2 = _x + width;
            _y2 = _y + height;
        }
    }
}