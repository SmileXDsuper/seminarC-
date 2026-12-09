Console.WriteLine("Введите любое число");
int number = Math.Abs(Convert.ToInt32(Console.ReadLine()));

//Math.Abs() - возвращает абсолютное значение числа, то есть число без знака. Например, Math.Abs(-5) вернет 5, а Math.Abs(5) также вернет 5.

for (int i = -number; i <= number; i++)
// for - цикл, который выполняется, пока условие (i <= number) истинно. В данном случае, цикл начинается с -number и продолжается до number включительно. На каждой итерации значение i увеличивается на 1.
{
    Console.Write(i + " ");
}

// int secondNumber = 0;
// if (number < 0)
// {
//     secondNumber = -number;
// }
// else
// {
//     secondNumber = number;
//     number = -number;
// }

// while (number <= secondNumber)
// {
//     Console.Write(number + " ");
//     number++;
// }
