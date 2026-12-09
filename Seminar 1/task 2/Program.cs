Console.WriteLine("Введите число недели");
int dayOfWeek = Convert.ToInt32(Console.ReadLine());
switch (dayOfWeek)
{
    case 1:
        Console.WriteLine("Понедельник");
        break;
    case 2:
        Console.WriteLine("Вторник");
        break;
    case 3:
        Console.WriteLine("Среда");
        break;
    case 4:
        Console.WriteLine("Четверг");
        break;
    case 5:
        Console.WriteLine("Пятница");
        break;
    case 6:
        Console.WriteLine("Суббота");
        break;
    case 7:
        Console.WriteLine("Воскресенье");
        break;
    default:
        Console.WriteLine("Неверное число недели");
        break;
}

// if (dayOfWeek > 7 || dayOfWeek < 1)
// {
//     Console.WriteLine("Неверное число недели");
// }
// if (dayOfWeek == 1) Console.WriteLine("Понедельник");
// if (dayOfWeek == 2) Console.WriteLine("Вторник");
// if (dayOfWeek == 3) Console.WriteLine("Среда");
// if (dayOfWeek == 4) Console.WriteLine("Четверг");
// if (dayOfWeek == 5) Console.WriteLine("Пятница");
// if (dayOfWeek == 6) Console.WriteLine("Суббота");
// if (dayOfWeek == 7) Console.WriteLine("Воскресенье");
