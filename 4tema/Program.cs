
using System;

class Program
{
    static void Main(string[] args)
    {
        try //выполняет код
        {
            Console.Write("введите возраст: ");
            int age = int.Parse(Console.ReadLine());

            if (age < 0 || age > 130)
                throw new ArgumentOutOfRangeException("неверный возраст!");

            Console.WriteLine($"ваш возраст: {age}");
        }
        catch (ArgumentOutOfRangeException) // ищет ошибки если возраст не подходит 
        {
            Console.WriteLine("ошибка: возраст слишком большой!");
        }
        catch (Exception ex) //этот ищет все остальные ошибки 
        {
            Console.WriteLine($"ошибка: {ex.Message}");
        }

        Console.ReadLine();
    }
}