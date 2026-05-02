using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace C__Interview_Practise.Models
{
   public interface IAnimal
    {
        public void sound();// interfaces menthod will be public by default
    }
    public interface ILndAni
    {
        public void features(); // it can not contain a static member
    }
    public abstract class test
    {
        public abstract int perimeter(int x);
    }
    public partial class PartialTest// partial class must be in same namespace and must have same access modifier
    {
        public void print() { Console.WriteLine(name); }// partial class allow many developer to work on big class simultaneously. When executed it is compiled in single class
    }


    public class Dog : IAnimal, ILndAni { // class is user defined prototype from which obj are created
        public void sound()
        {
            Console.WriteLine("Dog Barks");
        }
        public void features() { Console.WriteLine("this is a land animal"); }

    }// inhertitance allow one class to inherit the features of other class thus ensuring code resuability, extensability and establish natural hairarcy over the class
    public class shape : test// a class can inherit only one abstract class
    {
        public override int perimeter(int x)//override keyword is necessary 
        {
            return x * x;
        }
    }

}
