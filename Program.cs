Console.WriteLine("Введите количество чисел");
int N = Convert.ToInt32(Console.ReadLine()); 
int[] A = new int[N];
for (int i = 0; i < N; i++)
{
    Console.WriteLine($"Введите натуральное число {i+1}");
    A[i] = Convert.ToInt32(Console.ReadLine());
}
Console.WriteLine("Введите число k");
int k  = Convert.ToInt32(Console.ReadLine());
int s = 0;
for (int i = 0; i < N; i++)
{
    if (A[i] % k == 0)
    {
        s += A[i];
    }
}
Console.WriteLine($"Сумма элементов, кратных {k}: {s}");