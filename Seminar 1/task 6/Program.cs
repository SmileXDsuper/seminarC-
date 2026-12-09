Console.WriteLine("Введите первое число");
int firstNumber = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введите второе число");
int secondNumber = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введите третье число");
int thirdNumber = Convert.ToInt32(Console.ReadLine());

int maxNumber = firstNumber;
if (secondNumber > maxNumber)
{
    maxNumber = secondNumber;
}
if (thirdNumber > maxNumber)
{
    maxNumber = thirdNumber;
}
Console.WriteLine("Максимальное число: " + maxNumber);