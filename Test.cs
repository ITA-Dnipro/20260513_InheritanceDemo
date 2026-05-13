using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _20260513_InheritanceDemo
{
    public class Test : Circle
    {
        public Test(int x, int y, int radius)
           : base(x, y, radius)    // call the constructor of the base class
        {
        }

        //public override void Scale(double delta)
        //{

        //}
    }
}