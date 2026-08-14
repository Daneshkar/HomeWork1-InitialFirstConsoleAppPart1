// ایجاد شی برای ساخت عدد رندم
Random random = new Random();

//ساخت عدد رندم
int randomNumber = random.Next(1, 11);

// تعریف متغیر لوکال
int number1;
int number2;
int count = 0;

Console.WriteLine("--------------------------------Task by while----------------------------------------");

//لوپ نامحدود حدس عدد
while (true)
{
    //شمارش لوپ یا  تعداد حدس ها
    count++;

    //دریافت عدد حدس زده شده
    Console.Write("guess number between 1 and 10 : ");
    number1 = int.Parse(Console.ReadLine());

    //بررسی عدد حدس زده شده با عدد رندم 
    if (number1 == randomNumber)
    {
        Console.WriteLine("Congratulations!");

        // خروج از لوپ
        break;
    }
}

//نمایش تعداد تلاش ها
Console.WriteLine($"attempts: {count}");




Console.WriteLine("------------------------------------Task by for--------------------------------------");

//ریست مقدار شمارنده تعداد حدس ها
count = 0;

//لوپ محدود حدس عدد
for (int i = 1; i <= 5; i++)
{
    // مقدار دهی مجدد شمارنده تعداد تلاش
    count = i;

    //دریافت عدد حدس زده شده
    Console.Write("guess number between 1 and 10 : ");
    number2 = int.Parse(Console.ReadLine());

    //بررسی عدد حدس زده شده با عدد رندم 
    if (number2 == randomNumber)
    {
        Console.WriteLine("Congratulations!");

        // خروج از لوپ
        break; ;
    }
    //در صورت 5 بار اشتباه حدس زدن عدد صحیح رو چاپ کن
    else if (i == 5)
    {
        Console.WriteLine($"correct number = {randomNumber}");
    }
}
//نمایش تعداد تلاش ها
Console.WriteLine($"attempts: {count}");

