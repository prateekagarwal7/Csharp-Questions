using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Interview_Practise.Models
{   public class thread
    {

        private readonly object obj = new object();
        private int x = 0;
        public void increment(int x)// if i will define it as static then i will get error as static method can not access the inctance of class directly
        {
            lock (obj)
            {
                this.x = +x;
                
            }
            Console.WriteLine(x);
        }
        public async Task FetchData()
        {
            await (Task.Delay(2000));
            Console.WriteLine("data fetched");
        }
    }
}
