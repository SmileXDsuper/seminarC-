Console.WriteLine("Введите число: " );
int number = Convert.ToInt32(Console.ReadLine());
int number1 = 7;
int number2 = 23;

if (number % number2 == 0 && number % number1 == 0) // && = логическое "И" (AND), проверяет, делится ли число на оба числа одновременно, || = логическое "ИЛИ" (OR), проверяет, делится ли число хотя бы на одно из чисел
{
    Console.WriteLine("Число делится на " + number1 + " и " + number2);
}
else
{
    Console.WriteLine("Число не делится на " + number1 + " и " + number2);
}
