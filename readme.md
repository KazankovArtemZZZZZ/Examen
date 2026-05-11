# Задание 1 — Обмен значений

Фамилия Имя: Казанков Артём Легендович  
Вариант: 4

using System;

class Program
{
    static void Main()
    {
        int a = 5;
        int b = 10;
        
        Console.WriteLine($"До обмена: a = {a}, b = {b}");
        
        a = a + b;
        b = a - b;
        a = a - b;
        
        Console.WriteLine($"После обмена: a = {a}, b = {b}");
    }
}

<img src="da.png" alt="Результат выполнения">