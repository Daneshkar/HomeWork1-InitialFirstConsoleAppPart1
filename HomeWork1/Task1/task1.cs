
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace HomeWork1.Task1
{
    class Task1
    {
        // تعریف متغیر عدد صحیح
       private static int age = 32;
        // تعریف ثابت از نوع رشته
        private const string WellcomeMessage = "Wellcome to C#";


        // متد اجرای سوال یا تسک 1
        public static void RunTask_1()
        {
            Console.WriteLine($"Print age: {age}");
            Console.WriteLine($"Print message: {WellcomeMessage}");
        }


    }
}
