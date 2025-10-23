using Downcasting_Implicit_Explicit.Models;

namespace Downcasting_Implicit_Explicit
{
    public class Program
    {
        public static void Main(string[] args)
        {
            #region Implicit, Explicit
            //Manat manat = new(100);
            //Dollar dollar = (Dollar)manat;
            //Console.WriteLine(dollar.Usd);

            //Dollar dollar1 = new(manat.Azn / 1.7);
            //Console.WriteLine(dollar1.Usd);

            //int userId = 123;
            //string id = userId.ToString();

            //Console.WriteLine(id + "-" + id.GetType());

            //Console.WriteLine(AznToUsd(100));
            #endregion

            //StringList stringList = new();
            //stringList.Add("Muhammed");
            //stringList.Add("Aksin");
            //stringList.Add("Ilkin");

            //stringList.GetAll();


            //2
            //Celsius c = new Celsius(0);
            //Kelvin k = c; 

            //Console.WriteLine($"{k.Degree}K");


            //byte a = 5;
            //int b = a;

            //Eagle eagle1 = new Eagle();
            //Eagle eagle2 = new(); 
            //Shark shark1 = new();

            //Animal shark2 = new Shark(); 
            //Animal eagle3 = eagle1;

            //Animal[] animals = { eagle1, eagle2, eagle3, shark1, shark2 };
            //foreach (var item in animals)
            //{
            //    item.Eat();
            //}

            Eagle eagle1 = new Eagle();
            Animal eagle2 = eagle1;

            Eagle eagle3 = (Eagle)eagle2;

            object[] objects = { eagle1, "APA101", 56, eagle2, eagle3, true };

            foreach(var item in objects)
            {
                Eagle eagle = item as Eagle;
                if (eagle != null)
                {
                    eagle.Eat();
                }

                //if( item is Eagle eagle)
                //{
                //    eagle.Eat();
                //}
            }

        }
        #region  Implicit, Explicit
        public class Dollar
        {
            public double Usd { get; set; }
            public Dollar(double usd)
            {
                Usd = usd;
            }
        }
        public class Manat
        {
            public double Azn { get; set; }
            public Manat(double azn)
            {
                Azn = azn;
            }
            public static explicit operator Dollar(Manat manat)
            {
                return new Dollar(manat.Azn / 1.7);
            }
        }
        //static double AznToUsd(double azn)
        //{
        //    return azn / 1.7;
        //}
        #endregion

        public class StringList
        {
            private string[] arr;
            public StringList()
            {
                arr = new string[0];
            }
            public void Add(string item)
            {
                Array.Resize(ref arr, arr.Length + 1);
                arr[arr.Length - 1] = item;
               
            }
            public void GetAll()
            {
                foreach(var item in arr)
                {
                    Console.WriteLine(item);
                }
            }
        }
    }
}