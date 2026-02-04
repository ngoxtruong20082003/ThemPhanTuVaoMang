using System;

namespace ThemPhanTuVaoMang
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int Size = 10;
            int[] values = new int[Size];

            Console.WriteLine("Mang co 10 slot");
            Console.Write("Nhap so vao mang ");
            if (!int.TryParse(Console.ReadLine(), out int initialCount) || initialCount < 0 || initialCount > Size)
            {
                Console.WriteLine("So luong khong hop le");
                initialCount = 0;
            }

            for (int i = 0; i < initialCount; i++)
            {
                Console.Write($"Value[{i}]: ");
                if (!int.TryParse(Console.ReadLine(), out int v))
                {
                    Console.WriteLine("So khong hop le");
                    v = 0;
                }
                values[i] = v;
            }

            Console.WriteLine("Mang: " + string.Join(", ", values));

            Console.Write("Nhap gia tri can them: ");
            if (!int.TryParse(Console.ReadLine(), out int x))
            {
                Console.WriteLine("Gia tri them khong hop le");
                return;
            }

            Console.Write("Vi tri them 0 - 9");
            if (!int.TryParse(Console.ReadLine(), out int index) || index < 0 || index >= Size)
            {
                Console.WriteLine("Vi tri them khong hop le");
                return;
            }

            for (int i = Size - 1; i > index; i--)
            {
                values[i] = values[i - 1];
            }

           
            values[index] = x;

            Console.WriteLine("Mang sau khi them: " + string.Join(", ", values));
        }
    }
}
