

// تعریف متغییرها
int Number;
int sum=0;

// لوپ جریان برنامه
while (true)
{
    //بررسی احتمال خطا اجرا, 
    // کنترل مقدار ورودی کاربر که فقط عدد صحیح وارد کند
    try
    {
        // دریافت مقدار ورودی که عدد باید باشد
        Console.Write("Enter an integer number greater than 1 | number >= 1  :");
        Number = int.Parse(Console.ReadLine());

        // بررسی اعداد بزرگتر از یک
        if (Number > 1)
        {
            //پیمایش روی اعداد 1 تا مقدار ورودی
            for (int i = 1; i <= Number; i++)
            {
                // جداسازی اعداد فرد 1 تا مقدار ورودی
                if (i % 2 != 0)
                {
                    // جمع اعداد فرد
                    sum += i;
                }
            }

            // چاپ مجموع اعداد فرد
            Console.WriteLine($"sum number odd : {sum}");

            // خروج از لوپ
            break;
        }
        // بررسی  ورود عدد صفر و اعداد منفی
        else
        {
            Console.WriteLine("Invalid number!");
            // ادامه لوپ
            continue;
        }

    }
    // کنترل خطای اجرا در زمان ورود اعداد اعشاری بزرگتر از یک
    // کنترل خطای اجرا در زمان ورود رشته
    catch
    {

        Console.WriteLine("Invalid number!");
        // ادامه لوپ
        continue;
    }


}













