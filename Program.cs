var rnd = new Random();
Console.WriteLine("Введите размер массива");
int size = Convert.ToInt32(Console.ReadLine());
int[] mass = new int[size];
Console.Clear();
Console.WriteLine($"Сгенерированный массив из {size} элементов");

for (int i = 0; i < size; i++)
{
    mass[i] = rnd.Next(0, 101);
    Console.Write($"{mass[i]} ");
}

int firstMax = 0;
int secondMax = 0;

for (int i = 0; i < size; i++)
{
    if (firstMax == null || mass[i] > firstMax)
    {
        secondMax = firstMax;
        firstMax = mass[i];
    }
    else if ((secondMax == null || mass[i] > secondMax) && mass[i] != firstMax)
    {
        secondMax = mass[i];
    }
}


Console.WriteLine($"\n\nВторой по величине элемент массива = {secondMax}");
