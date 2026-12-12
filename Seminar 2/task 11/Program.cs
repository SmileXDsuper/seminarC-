Console.WriteLine("Введите первое число: " );
int number1 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введите второе число: " );
int number2 = Convert.ToInt32(Console.ReadLine());
int i = 0;
if (number1 % number2 == 0)
{
    i = number1 / number2;
    Console.WriteLine("Результат деления: " + i);
}
else
{
    i = number1 % number2;
    Console.WriteLine("Остаток от деления: " + i);
}
Console.WriteLine();
