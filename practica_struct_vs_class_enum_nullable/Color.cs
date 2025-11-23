using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica_struct_vs_class_enum_nullable
{
    internal struct Color
    {
        public int r;
        public int g;
        public int b;
        public int R
        {
            get { return r; }
            set
            {
                if (value >= 0 || value <= 255)
                {
                    r = value;
                }
                else
                {
                    Console.WriteLine("Должно быть от 0 до 255.");
                }
            }

        }
        public int G
        {
            get { return g; }
            set
            {
                if (value >= 0 || value <= 255)
                {
                    g = value;
                }
                else
                {
                    Console.WriteLine("Должно быть от 0 до 255.");
                }
            }
        }
        public int B
        {
            get { return b; }
            set
            {
                if (value >= 0 || value <= 255)
                {
                    b = value;
                }
                else
                {
                    Console.WriteLine("Должно быть от 0 до 255.");
                }
            }
        }
        public Color(int r, int g, int b)
        {
            this.r = r;
            this.g = g;
            this.b = b;
        }
        public override string ToString()
        {
            return $"RGB ({r}, {g}, {b})";
        }
    }
}
