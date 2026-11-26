using System;
using Tyuiu.SelivonenkoYuA.Sprint2.Task6.V4.Lib;

namespace Tyuiu.SelivonenkoYuA.Sprint2.Task6.V4
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #2 | Выполнил: Селивоненко Ю. А. | ИСПБ 26 1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #                                                                *");
            Console.WriteLine("* Тема: Получение результата из switc                                     *");
            Console.WriteLine("* Задание #                                                               *");
            Console.WriteLine("* Вариант #                                                               *");
            Console.WriteLine("* Выполнил: Селивоненко Юлия | ИСПБ 26                                    *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ                                                                 *");
            Console.WriteLine("* По заданному номеру масти m (1 <= m <= 4) определить название масти     *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ                                                         *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Введите номер масти (1-4):");
            int m = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ                                                               *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Название масти: " + ds.FindCardSuit(m));

            Console.ReadKey();
        }
    }
}
