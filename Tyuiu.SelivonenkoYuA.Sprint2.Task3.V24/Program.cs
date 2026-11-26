using System;
using Tyuiu.SelivonenkoYuA.Sprint2.Task3.V24.Lib;

namespace Tyuiu.SelivonenkoYuA.Sprint2.Task3.V24
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #2 | Выполнил: Селивоненко Ю. А. | ИСПБ 26 1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #                                                                *");
            Console.WriteLine("* Тема: Вложенные операторы if - els                                      *");
            Console.WriteLine("* Задание #                                                               *");
            Console.WriteLine("* Вариант #2                                                              *");
            Console.WriteLine("* Выполнил: Селивоненко Юлия | ИСПБ 26                                    *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ                                                                 *");
            Console.WriteLine("* Написать программу, которая вычисляет требуемое значение функции        *");
            Console.WriteLine("* с использованием вложенных операторов if-else, где пользователь вводи   *");
            Console.WriteLine("* значение переменной X с клавиатуры. Округлить до трех знако             *");
            Console.WriteLine("* после запятой                                                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ                                                         *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Введите значение переменной X:");
            double x = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ                                                               *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Значение функции = " + ds.Calculate(x));

            Console.ReadKey();
        }
    }
}
