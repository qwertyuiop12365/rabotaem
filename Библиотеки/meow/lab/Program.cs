using System;
using liblib; 


int n = 4;  
int m = 8; 
int[,] matrix = new int[n, m];

Console.WriteLine($"Введите матрицу {n}x{m}:");
for (int i = 0; i < n; i++)
{
    for (int j = 0; j < m; j++)
    {
        Console.Write($"matrix[{i},{j}] = ");
        matrix[i, j] = int.Parse(Console.ReadLine()!);
    }
}

for (int i = 0; i < n; i++)
{
    for (int j = 0; j < m; j++)
    {
        Console.Write($"{matrix[i, j],6}");
    }
    Console.WriteLine();
}

double result = LIBrary.Geometric(matrix);
Console.WriteLine($"Сред.геомет. положит.элементов: {result:F2}");

