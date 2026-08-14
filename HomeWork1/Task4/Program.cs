
// تعریف کلمه مخفی
string secretWord = "CSharp";
string guessWord;
int count = 0;

while (true)
{

    //شمارش لوپ یا  تعداد حدس ها
    count++;

    //دریافت کلمه حدس زده شده
    Console.Write("guess secretWord and enter : ");
    guessWord = Console.ReadLine();

    //مقایسه کلمه دریافت شده با کلمه مخفی
    if (guessWord == secretWord)
    {
        Console.WriteLine("Congratulations! ,correct guess ");
        break;
    }
    //کلمه اشتباه حدس زده شد
    else
    {
        Console.WriteLine("incorrect guess, again attempts . . .! ");
        Console.WriteLine("");
    }

}
//نمایش تعداد تلاش ها
Console.WriteLine($"attempts : {count}");