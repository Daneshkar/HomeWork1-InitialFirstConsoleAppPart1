//اجرای کد تسک 2 
using HomeWork1.Task2;

Console.WriteLine("------------------------Task2------------------------");



//ایجاد شی کاربر
Person person = new Person();

//دریافت نام وسن کاربر
Console.Write("please enter Name:");
person.Name = Console.ReadLine();
Console.Write("please enter Age:");
person.Age = Console.ReadLine();
person.PrintMessage();


//تبدیل سن به عدد صحیح
Console.WriteLine("please for convert age to int enter key . . .");
string key = Console.ReadLine();
if (key != null)
{
    person.AgeToInt();
    Console.WriteLine("converted to int");
}
