using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task6
{
    public struct Point
    {
        public int X;
        public int Y;

        public void Move(int dx, int dy)
        {
            X += dx;
            Y += dy;
        }

        public string PrintCoordinates()
        {
            return $"Точка: ({X}, {Y})";
        }
    }
}
