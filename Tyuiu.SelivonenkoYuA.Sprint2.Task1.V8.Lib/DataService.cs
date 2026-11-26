using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.SelivonenkoYuA.Sprint2.Task1.V8.Lib
{
    public class DataService : ISprint2Task1V8
    {
        public bool[] GetLogicOperations(int a, int b, int c, int d)
        {
            bool[] res = new bool[6];

            res[0] = (a + 1 <= b) | (c == d);
            res[1] = (a >= b) & (c > d);
            res[2] = (a != b) || (c < d);
            res[3] = (a <= b) && (c >= d);
            res[4] = !(a < b);
            res[5] = (a == b) ^ (c + 1 > d);

            return res;
        }
    }
}
