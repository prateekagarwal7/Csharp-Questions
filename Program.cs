
using C__Interview_Practise.Models;// its a method to keep one set of classes different from other set of classes
using System.Collections;

//using A = C__Interview_Practise.Models // alias in namespace
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;// multi treading is used to run/perform multiple task at the same time by concurrently executing the different tread
// tread is smallest unit of execution
using System.Threading.Tasks;// multi teasking
public class forouttest
{
    public int g;
    public void sum(out int x)
    {
        x = 80;
        x += x;
        Console.WriteLine(g);
    }
    public void sqr(ref int x) {
        x *= x;
        Console.WriteLine(g);
    }
}


class Program
{
    enum days  {monday, tuesday, sunday};//enum is a value data type that defines name set of named constant
    
    
    public static void Main()
    {
        Dog dog = new Dog();// this is early bindidng -> compiler at time of excution know that type of oject it is and what properties and method it has. It is static object
        dog.features();
        dog.sound();
        foreach (var d in Enum.GetValues(typeof(days))) {// Enum.GetValues(typeof()) is used to interate over the enum
            Console.WriteLine((int)d);
        }
        forouttest t = new forouttest();

        t.sum(out t.g);// at time of using out we need not to define the variable at declaration but it is mendatory to define it value before exiting a function where value is passed as reference type
        t.sqr(ref t.g);// ref is a keyword that is used to pass value by reference what ever changes made to the argument while doing data processing inside the menthod will be reflected when returning from it
        int[][] arr = { new int[] { 1, 23, 4 }, new int[7], new int[7], new int[8] };// this is jagged array it is array of array the number of row woud be fixed at time of declaration but not number of columns
        var v = (name:"Alice",age:23);// this is tuple -> this is simple data structure that is used to group similar type of values without using class (only uptill 8 values it can hold)
        var x = ("prateek", 23);
        var (name, age) = x;
        Console.WriteLine(name);// deconstructing the tuple

        

        dynamic obj = "c#";// it is late binding at compile time it is not know what type of object it is and what are its properties. It can be implemented by using the virtual function
        Console.WriteLine(obj.GetType());

        Thread th = new Thread(() => {
            for(int i = 0; i < 5; i++)
            {
                Console.WriteLine("this is the thread :" + i);
                Thread.Sleep(500);// delay of 5 sec
            }
            });
        th.Start();
        for(int i = 0;i<10;i++)
        {
            Console.WriteLine(i);
        }
        Task task1 = new Task(() => {
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("this is the task1 :" + i);
                Thread.Sleep(500);// delay of 5 sec
            }
        });

        Task task2 = new Task(() => {
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("this is the task2 :" + i);
                Thread.Sleep(500);// delay of 5 sec
            }
        });
        task1.Start();
        task2.Start();
        Task.WaitAll(task1,task2);
        thread threadclass = new thread();
        Thread th2 = new Thread(()=>threadclass.increment(1));
        Thread th3 = new Thread(() => threadclass.increment(10));
        th2.Start();
        th3.Start();
        // threadpool making thread and consuming it is resource intensive task so what we can do is make a thread pool and it allocates the freed up thread
        ThreadPool.QueueUserWorkItem(_ => threadclass.increment(20));
        //await threadclass.FetchData();// u await there must be a task

        language lang = new language();
        language.LanguageDelegate del = lang.setterlang;// if i will use the lang (instance of class over here then i will get the error bcoz delegate if type in itself not the method or attribute)
        del("german");
        StringBuilder sb = new StringBuilder("geeks");
        Console.WriteLine(sb.ToString());//converting string builder in string
        Console.WriteLine(sb.Append("forgeeks"));
        String s = "hello";
        s += "world";
        Console.WriteLine(s);

        // Linq // language integrated query it is special feature of .NET that allows us to sort, refactor, aggregate, and filter data source that many be entity, sql , xml
        List<string> list = new List<string> { "this is my laptop", "this is my company", "this is hyderabad"};
        List<string> ls = list.Where(t=>t.Contains("my")).Select(l=>l).ToList();// this is method format
        Console.WriteLine(ls.Count);
        for (int i = 0;i < ls.Count;i++)
        {
            Console.WriteLine(ls[i]);
        }
        int vari = lang.genericex<int>(10);// calling of generic method
        Hashtable ht = new Hashtable();
        ht.Add("ONE", 1);
        ht.Add("Two", 2);
        foreach (DictionaryEntry e in ht)
        {
            Console.WriteLine($"{e.Key}:{e.Value}");
        }
        int boxing = 10;
        Object obj1 = boxing;
        Console.WriteLine(obj1);
        Object obj2 = "hello";
        Console.WriteLine((string)obj2);
        int[] ar = new int[3];//fixed size
        ar[0] = 1;
        ar[1] = 2;
        ArrayList arr = new ArrayList();//dynamic size
        arr.Add(null);
        arr.Add("string");
        Console.ReadLine();

        //this is query format
        //var r = from ls in list where ls.Contains("my") select ls;


    }
}
