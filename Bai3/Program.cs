using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai3
{

    internal class Program
    {
        static bool LaSoNguyenTo(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0)
                    return false;

            }
            return true;
        }
        static void Main(string[] args)
        {

            Console.Write("Nhap so dong: ");
            int n = int.Parse(Console.ReadLine());
            Console.Write("Nhap so cot: ");
            int m = int.Parse(Console.ReadLine());
            int[,] a = new int[n, m];
            // a. Nhap ma tran va xuat ma tran
            Console.WriteLine("\n=== Nhap ma tran ===");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    Console.Write("a[" + i + "," + j + "]: ");
                    a[i, j] = int.Parse(Console.ReadLine());
                }
            }

            Console.WriteLine("=== Ma tran vua nhap ===");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    Console.Write(a[i, j] + " ");
                }
                Console.WriteLine();
            }

            // b.Tim kiem phan tu trong ma tran
            Console.Write("Nhap gia tri can tim: ");
            bool found = false;
            int x = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if (a[i, j] == x)
                    {
                        Console.WriteLine("Tim thay {0} tai vi tri [{1}, {2}]", x, i, j);
                        found = true;
                    }
                }
            }
            if (!found)
            {
                Console.WriteLine("Khong tim thay {0} trong ma tran: ", x);
            }

            // c. Xuat cac phan tu la so nguyen to
            Console.WriteLine("Cac phan tu la so nguyen to trong ma tran: ");
            int[] temp = new int[n * m];
            int countt = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if (LaSoNguyenTo(a[i, j]))
                    {
                        bool trung = false;
                        for (int k = 0; k < countt; k++)
                        {
                            if (temp[k] == a[i, j])
                            {
                                trung = true;
                                break;
                            }
                        }
                        if (!trung)
                        {
                            temp[countt] = a[i, j];
                            countt++;
                        }
                    }

                }
            }
            for (int h = 0; h < countt; h++)
            {
                Console.Write(temp[h] + " ");
            }


            // e. Tim dong co nhieu so nguyen to nhat 
            int maxCount = 0;
            int[] countdong = new int[n];
            for (int i = 0; i < n; i++)
            {
                int count = 0;
                for (int j = 0; j < m; j++)
                {
                    if (LaSoNguyenTo(a[i, j]))
                        count++;
                }
                countdong[i] = count;
                if (count > maxCount)
                {
                    maxCount = count;
                }
            }
            Console.WriteLine();
            if (maxCount == 0)
            {
                Console.WriteLine("Khong co so nguyen to nao trong ma tran");
            }
            else
            {
                Console.Write("Cac dong co nhieu so nguyen to nhat (co {0} so nguyen to): ", maxCount);
                for (int i = 0; i < n; i++)
                {
                    if (countdong[i] == maxCount)
                    {
                        Console.Write("Dong {0} ", i);
                    }
                }
            }


        }


    }
}
