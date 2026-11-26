using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.SelivonenkoYuA.Sprint2.Task2.V11.Lib
{
    public class DataService : ISprint2Task2V11
    {
        public bool CheckDotInShadedArea(int x, int y)
        {
            bool res = false;

            if ((y >= 3 && y <= 4) && (x >= 2 && x <= 4))
            {
                res = true;
            }

            if ((y >= 3 && y <= 5) && (x >= 6 && x <= 8))
            {
                res = true;
            }

            if (y == 5 && (x >= 11 && x <= 12))
            {
                res = true;
            }

            if ((y >= 6 && y <= 7) && (x >= 1 && x <= 4))
            {
                res = true;
            }

            if ((y >= 6 && y <= 11) && (x >= 5 && x <= 11))
            {
                res = true;
            }

            if (y == 8 && x == 12)
            {
                res = true;
            }

            if (y == 11 && (x >= 4 && x <= 5))
            {
                res = true;
            }

            if (y == 12 && (x >= 4 && x <= 5))
            {
                res = true;
            }

            if (y == 12 && (x >= 8 && x <= 10))
            {
                res = true;
            }

            return res;
        }
    }
}
