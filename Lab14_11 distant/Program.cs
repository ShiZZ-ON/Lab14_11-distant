//5 вариант средний уровень

void disper(in int[] data, out double average)
{
    double sum = 0;
    for (int i = 0; i < data.Length; i++)
        sum += data[i];
    average = sum / data.Length;
}

double get(int[] data)
{
    double avg;
    disper(data, out avg);

    double sumSq = 0;
    for (int i = 0; i < data.Length; i++)
    {
        double diff = data[i] - avg;
        sumSq += diff * diff;
    }
    return sumSq / data.Length;
}

void Print(params int[] mas)
{
    foreach (int x in mas) Console.Write($"{x} ");
    Console.WriteLine();
}

int[] experiments = { 12, 15, 11, 18, 14, 16, 13, 17 };

Print(experiments);

double average;
disper(experiments, out average);
double variance = get(experiments);

Console.WriteLine($"среднее арифметическое: {average:F3}");
Console.WriteLine($"дисперсия: {variance:F3}");
