using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Interview_Practise.Models
{
    public partial class PartialTest
    {
        int age; string name;// the member of partial class must in in single file
        public PartialTest(int age, string name)
        {
            this.age = age; this.name = name;

        }
    }
}