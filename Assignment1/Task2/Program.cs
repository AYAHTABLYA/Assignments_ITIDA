using System;

namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Shape[] shapes = new Shape[] {

        new Circle(5),
        new Rectangle(4, 6),
        new Triangle(3, 4)

        };
            foreach (var shape in shapes)
            {
                shape.Describe();
                if (shape is IDrawable drawable)
                {
                    drawable.Draw();
                }
            }
            Console.ReadLine();






        }






        interface IDrawable
        {
            void Draw();
        }

        public abstract class Shape
        {

            public abstract double Area();

            protected void Print(string drawing)
            {
                Console.WriteLine(drawing);
            }

            public void Describe()
            {
                Console.WriteLine($"This is a {this.GetType().Name} with an area of {Area()}");
            }

        }

        class Circle : Shape, IDrawable
        {
            public double Radius { get; set; }
            public Circle(double radius)
            {
                Radius = radius;
            }
            public override double Area()
            {
                return Math.PI * Radius * Radius;
            }
            public void Draw()
            {
                Print(
                @"   ***
 *     *
*       *
*       *
 *     *
   ***");
            }
        }


        class Rectangle : Shape, IDrawable
        {
            public double Width { get; set; }
            public double Height { get; set; }
            public Rectangle(double width, double height)
            {
                Width = width;
                Height = height;
            }
            public override double Area()
            {
                return Width * Height;
            }

            public void Draw()
            {
                Print(
            @"+---------+
|         |
|         |
|         |
+---------+");
            }



        }

        class Triangle : Shape, IDrawable
        {
            public double Base { get; set; }
            public double Height { get; set; }
            public Triangle(double @base, double height)
            {
                Base = @base;
                Height = height;
            }
            public override double Area()
            {
                return 0.5 * Base * Height;
            }

            public void Draw()
            {
                Print(
            @"    *
   * *
  *   *
 *     *
*********");
            }

        }

        }


}














    
