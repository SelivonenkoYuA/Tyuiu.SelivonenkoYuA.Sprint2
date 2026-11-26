using System;
using Tyuiu.SelivonenkoYuA.Sprint2.Task5.V5.Lib;

namespace Tyuiu.SelivonenkoYuA.Sprint2.Task5.V5
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #2 | Выполнил: Селивоненко Ю. А. | ИСПБ 26 1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #                                                                *");
            Console.WriteLine("* Тема: Оператор switc                                                    *");
            Console.WriteLine("* Задание #                                                               *");
            Console.WriteLine("* Вариант #                                                               *");
            Console.WriteLine("* Выполнил: Селивоненко Юлия | ИСПБ 26                                    *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ                                                                 *");
            Console.WriteLine("* По заданному номеру карты k (6 <= k <= 14) определить достоинство карты *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ                                                         *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Введите номер карты (6-14):");
            int k = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ                                                               *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Достоинство карты: " + ds.FindCardValue(k));

            Console.ReadKey();
        }
    }
}
