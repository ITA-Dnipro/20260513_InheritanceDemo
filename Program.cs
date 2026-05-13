using System.Security.Cryptography;

namespace _20260513_InheritanceDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Circle c1 = new Circle(5, 6, 3);

            int x1 = c1.GetX();

            Print(c1);

            c1.Move(-1, -1);

            Print(c1);

            Console.ForegroundColor = ConsoleColor.Red;
            Rectangle r1 = new Rectangle(10, 20, 30, 40);
            Print(r1);

            r1.Move(-5, -5);
            Print(r1);

            #region Polymorphism

            Figure2D c2 = new Circle(15, 16, 5);    // upcasting: a Circle is a Figure2D

            Figure2D r2 = new Rectangle(100, 200, 300, 400);    // upcasting: a Rectangle is a Figure2D

            Console.Write("r2 ---> ");
            Print((Rectangle)r2);    // downcasting: r2 is actually a Rectangle, so we can cast it back to Rectangle

            r2.Move(-50, -50);
            //Move(r2);
            
            Console.Write("r2 ---> ");
            Print((Rectangle)r2);


            Figure2D[] figures = new Figure2D[]
            {
                r1, 
                r2, 
                c1, 
                c2,
                new Rectangle(20, 4, 31, 12),
            };

            // move all figures in the picture by (1, 2)
            for (int i = 0; i < figures.Length; i++)
            {
                figures[i].Move(1, 2);
            }

            for (int i = 0; i < figures.Length; i++)
            {
                figures[i].Scale(1.5);
            }


            #endregion

        }

        public static void Move(Figure2D f)
        {
            if (f is Rectangle)
            {
                Rectangle r = (Rectangle)f;   // downcasting: f is actually a Rectangle, so we can cast it back to Rectangle
                r.Move(-5, -5);
                return;
            }

            f.Move(-1, -1);
        }

        private static void Print(Circle c)
        {
            Console.WriteLine($"Circle: x = {c.GetX()}, y = {c.GetY()}, radius = {c.GetRadius()}");
        }

        private static void Print(Rectangle r)
        {
            Console.WriteLine($"Rectangle: x = {r.GetX()}, y = {r.GetY()}, x2 = {r.X2}, y2 = {r.Y2}");
        }
    }
}
