using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Rectangle st = new Rectangle();
            st.height = 2;
            st.width = 3;

            st.Show();

            Console.WriteLine($"Периметр = {st.Perimetr()}");
            Console.ReadKey();
        }
        class Rectangle
        {
            public double height;
            public double width;
            public void Show()
            {
                Console.WriteLine($"высота = {height} ширина = {width}");
            }
            public double Perimetr()
            {
                return (height * width);
            }
        }
    }
}
