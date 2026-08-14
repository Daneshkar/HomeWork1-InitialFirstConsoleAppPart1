using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork1.Task2
{
    class Person
    {
        public string Name { get; set; }
        public string Age { get; set; }
       

        //convert Age to int
        public int AgeToInt()
        {
            return Convert.ToInt16(Age);
        }

        //Print Message with name and age
        public void PrintMessage()
        {
            Console.WriteLine($"Hello,[{Name}].You are [{Age}] years old");
        }

    }


}
