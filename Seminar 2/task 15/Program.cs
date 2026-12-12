Console.WriteLine("Введите число больше чем двухзначное: ");

int number = Convert.ToInt32(Console.ReadLine());

number = number < 0 ? -number : number; // ? - своего рода "if" в одну строку, проверяет, является ли число отрицательным, и если да, то делает его положительным, ":" - else оставляет без изменений.
string numberStr = number.ToString();



if (numberStr.Length < 3)
{
    Console.WriteLine("Вы ввели число меньше чем трехзначное");
}
else
{
    Console.WriteLine("Третья цифра числа: " + numberStr[2]);
}


