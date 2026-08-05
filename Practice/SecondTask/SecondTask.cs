using System;
using System.Collections.Generic;
using System.Text;

namespace Practice.SecondTask
{
    internal class SecondTask
    {
        public string DrawingRhombus(int N)
        {
            StringBuilder result = new StringBuilder();

            int center = N / 2;

            for (int row = 0; row < N; row++)
            {
                int distance = Math.Abs(center - row);
                int left = distance;
                int right = N - distance - 1;

                for (int column = 0; column < N; column++)
                {
                    if ((column == left || column == right) &&
                        !(row == center && column == center))
                    {
                        result.Append("X");
                    }
                    else
                    {
                        result.Append(" ");
                    }
                }

                result.AppendLine();
            }

            return result.ToString();
        }
    }
}