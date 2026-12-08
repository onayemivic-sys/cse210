using System;
using System.Collections.Generic;
class Program
{
    static void Main(string[] args)
    {
    //list for different shapes 
      List <Shapes> shapes = new List<Shapes>();

      //Add the shapes to the list
     shapes.Add(new Square("Red",5));
     shapes.Add(new Square("Blue",4));

     shapes.Add(new Rectangle("Green",8,4));
     shapes.Add(new Rectangle("Yellow",6,3));

     shapes.Add(new Circle ("Purple",3));
     shapes.Add(new Circle("Orange", 5));

     // go through the list and display each shape's

     foreach (Shapes shape in shapes)
     {
       Console.WriteLine($"Color: {shape.GetColor()}");
       Console.WriteLine($"Area: {shape.GetArea():F2}");
       Console.WriteLine("----------------");
     }
    }
}