using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Interview_Practise.Models
{
    public sealed class sealedtest// the class can not be inherited
    {

    }
    public class sealedmethod
    {
        public virtual void sealedmet()//virtual function are required to extend the functionality so it is type of polymophism and override keywork is also used
        {
            Console.WriteLine("this is sealed method");
        }
    }
    public class inheritedsealed : sealedmethod
    {
        public sealed override void sealedmet()
        {
            Console.WriteLine("Now this method is sealed");
            //base.sealedmet(); base keywork id used to call the base class function
        }
    }
}
