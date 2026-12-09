Console.WriteLine("Введите первое число");
int firstNumber = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введите второе число");
int secondNumber = Convert.ToInt32(Console.ReadLine());
secondNumber = secondNumber * secondNumber;
if (firstNumber == secondNumber)
{
    Console.WriteLine("Да");
}
else
{
    Console.WriteLine("Нет");
}