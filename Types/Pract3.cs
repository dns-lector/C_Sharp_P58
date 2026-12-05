using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Types
{
    internal class Pract3
    {
        public void Run()
        {

        }
    }
}
namespace C_Sharp_P58.Generators
{
    public class OddNumbers
    {
        public int[] Generate(int count)
        {
            var res = new int[count];
            for (int i = 0; i < count; i++)
            {
                res[i] = 2 * i + 1;
            }
            return res;
        }
    }
}
// https://materials.itstep.org/content/350d5557-4608-4621-a890-7427bd60c7bd/uk
