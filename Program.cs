// // // // // Задание 1.1

// // // // string[] days = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };

// // // // for (int i = days.Length - 1; i >= 0; i--)
// // // // {
// // // //     Console.WriteLine($"{i}: {days[i]}");
// // // // }

// // // // // Задание 1.2

// // // // double[] temps = { -3.5, 0, 2.5, 5.0, -1.2, 4.8, 3.1 };

// // // // foreach (double temp in temps)
// // // // {
// // // //     Console.Write(temp + " ");
// // // // }

// // // // Console.WriteLine();

// // // // // Задание 2

// // // // int[] prices = { 120, 45, 300, 80, 15, 210 };

// // // // int sum = 0;
// // // // int count = 0;

// // // // foreach (int price in prices)
// // // // {
// // // //     sum += price;

// // // //     if (price > 100)
// // // //     {
// // // //         count++;
// // // //     }
// // // // }

// // // // double average = (double)sum / prices.Length;

// // // // Console.WriteLine($"Сумма цен: {sum}");
// // // // Console.WriteLine($"Средняя цена: {average}");
// // // // Console.WriteLine($"Товаров дороже 100: {count}");
// // // // // Задание 3

// // // // int min = prices[0];
// // // // int maxIndex = 0;

// // // // for (int i = 1; i < prices.Length; i++)
// // // // {
// // // //     if (prices[i] < min)
// // // //     {
// // // //         min = prices[i];
// // // //     }

// // // //     if (prices[i] > prices[maxIndex])
// // // //     {
// // // //         maxIndex = i;
// // // //     }
// // // // }

// // // // Console.WriteLine($"Минимальная цена: {min}");
// // // // Console.WriteLine($"Индекс самого дорогого товара: {maxIndex}");
// // // // // Задание 4

// // // // int[] balance = { 100, -50, 20, -5, 0, 75 };

// // // // for (int i = 0; i < balance.Length; i++)
// // // // {
// // // //     if (balance[i] < 0)
// // // //     {
// // // //         balance[i] = 0;
// // // //     }
// // // // }

// // // // Console.WriteLine("Изменённый массив:");

// // // // foreach (int item in balance)
// // // // {
// // // //     Console.Write(item + " ");
// // // // }

// // // // Console.WriteLine();

// // // // Задание 5

// // // int[] numbers = new int[5];

// // // for (int i = 0; i < numbers.Length; i++)
// // // {
// // //     Console.Write($"Введите число {i + 1}: ");
// // //     numbers[i] = int.Parse(Console.ReadLine());
// // // }

// // // Console.WriteLine("Массив в обратном порядке:");

// // // for (int i = numbers.Length - 1; i >= 0; i--)
// // // {
// // //     Console.Write(numbers[i] + " ");
// // // }

// // // Console.WriteLine();

// // // int evenCount = 0;

// // // foreach (int number in numbers)
// // // {
// // //     if (number % 2 == 0)
// // //     {
// // //         evenCount++;
// // //     }
// // // }

// // // Console.WriteLine($"Количество чётных чисел: {evenCount}");

// // // Задание 6

// // string[] names = { "Анна", "Игорь", "Мария", "Олег", "Ольга" };

// // Console.Write("Введите имя для поиска: ");
// // string searchName = Console.ReadLine() ?? "";

// // bool found = false;

// // for (int i = 0; i < names.Length; i++)
// // {
// //     if (string.Equals(names[i], searchName, StringComparison.OrdinalIgnoreCase))
// //     {
// //         Console.WriteLine($"Имя найдено. Позиция: {i + 1}");
// //         found = true;
// //         break;
// //     }
// // }

// // if (found == false)
// // {
// //     Console.WriteLine("Не найдено");
// // }

// Итоговая задача. Журнал оценок

int[] grades = { 5, 4, 3, 5, 4, 2, 5, 4 };

Console.WriteLine("Журнал оценок:");

foreach (int grade in grades)
{
    Console.Write(grade + " ");
}

Console.WriteLine();

int sum = 0;
int min = grades[0];
int max = grades[0];
int count2 = 0;
int count5 = 0;

for (int i = 0; i < grades.Length; i++)
{
    sum += grades[i];

    if (grades[i] < min)
        min = grades[i];

    if (grades[i] > max)
        max = grades[i];

    if (grades[i] == 2)
        count2++;

    if (grades[i] == 5)
        count5++;
}

double average = (double)sum / grades.Length;

Console.WriteLine($"Средняя оценка: {average}");
Console.WriteLine($"Наибольшая оценка: {max}");
Console.WriteLine($"Наименьшая оценка: {min}");
Console.WriteLine($"Количество двоек: {count2}");
Console.WriteLine($"Количество пятёрок: {count5}");

if (average >= 4.5)
    Console.WriteLine("Отличник");
else if (average >= 3.5)
    Console.WriteLine("Хорошист");
else
    Console.WriteLine("Есть над чем поработать");

// // Дополнительное задание ★★★

// int[] arr = { 1, 2, 3, 4, 5, 6 };

// for (int i = 0; i < arr.Length / 2; i++)
// {
//     int temp = arr[i];
//     arr[i] = arr[arr.Length - 1 - i];
//     arr[arr.Length - 1 - i] = temp;
// }

// Console.WriteLine("Перевёрнутый массив:");

// foreach (int number in arr)
// {
//     Console.Write(number + " ");
// }

// Console.WriteLine();