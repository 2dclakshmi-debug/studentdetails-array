using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace studentdetails_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] sids = new int[3];
            string[] snames = new string[3];
            int[] sAges = new int[3];
            for(int i = 0; i < 3; i++)
            {
                Console.WriteLine("Enter student id :");
                sids[i] = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter student Name :");
                snames[i] = Console.ReadLine();
                Console.WriteLine("Enter student Age :");
                sAges[i] = Convert.ToInt32(Console.ReadLine());
            }
            Console.WriteLine("Enter Student id to search :");
            int search=int.Parse(Console.ReadLine());
            for (int j = 0; j < 3; j++)
            {
                if (sids[j] == search)
                {
                    Console.WriteLine("student id is {0}", sids[j]);
                    Console.WriteLine("Student name is {0}", snames[j]);
                    Console.WriteLine("Student Age is {0}", sAges[j]);
                }
            }

        }
       
    }
}
