Console.WriteLine("Сколько чисел вы хотите ввести?");
int n = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введите числа:");
int nums = 0;
for (int i = 0; i < n; i++)
{
    if (Convert.ToInt32(Console.ReadLine()) % 2 == 1)
    {
        nums++;
    }
}
Console.WriteLine($"Всего нечетных чисел: {nums}");