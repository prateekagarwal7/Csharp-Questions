using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Interview_Practise.Models
{
 public class language
    {
        public string Name { get; set; }
        public language(): this("hindi") {// constructor chaining -> calling constructor of same class or base class 
            Console.WriteLine("this is language");
        }
        public language(string name)  {

            this.Name = name;
            Console.WriteLine(" this is " + name + "language");
        }
        public delegate void LanguageDelegate(string name);// delegate is the reference data type of the variable 
        public void setterlang(string name)
        {
            this.Name = name;
        }
        public T genericex<T>(T vari)
        {
            Console.WriteLine(vari);// this is how generic method are made-> it allow developer to make a class or function that may work with any data type, hence allowing code reusability and it detects error at compile time and avoid the over burden of boxing and unboxing
            return vari;
        }
    }
    class indianlanguage:language
    {
        indianlanguage():base() { }// base keywork is used to access the constuctor of the base class in constructor chaining
    }
    


}
