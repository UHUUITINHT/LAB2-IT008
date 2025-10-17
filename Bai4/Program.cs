using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Bai4
{
    internal class PhanSo
    {
        public int Tu { get; set; }
        public int Mau { get; set; }
        public PhanSo(int tu = 0, int mau = 1)
        {
            if (mau == 0)
                throw new Exception("Mau so khong duoc bang 0");
            Tu = tu;
            Mau = mau;
            RutGon();
        }
        private void RutGon()
        {
            int gcd = UCLN(Math.Abs(Tu), Math.Abs(Mau));
            Tu /= gcd;
            Mau /= gcd;
            if (Mau < 0)
            {
                Tu = -Tu;
                Mau = -Mau;
            }


        }
        private int UCLN(int a, int b)
        {
            while (b != 0)
            {
                int r = a % b;
                a = b;
                b = r;
            }
            return a;

        }
        public static PhanSo operator +(PhanSo a, PhanSo b)
        {
            return new PhanSo(a.Tu * b.Mau + b.Tu * a.Mau, a.Mau * b.Mau);
        }
        public static PhanSo operator -(PhanSo a, PhanSo b)
        {
            return new PhanSo(a.Tu * b.Mau - b.Tu * a.Mau, a.Mau * b.Mau);
        }
        public static PhanSo operator *(PhanSo a, PhanSo b)
        {
            return new PhanSo(a.Tu * b.Tu, a.Mau * b.Mau);
        }
        public static PhanSo operator /(PhanSo a, PhanSo b)
        {
            if (b.Tu == 0)
                throw new DivideByZeroException("Khong the chia cho phan so co tu = 0");
            return new PhanSo(a.Tu * b.Mau, a.Mau * b.Tu);
        }
        public double GiaTri
        {
            get { return (double)Tu / Mau; }
        }
        public override string ToString()
        {
            if (Tu == 0)
                return "0";
            if (Mau == 1)
                return Tu.ToString();
            return $"{Tu}/{Mau}";
        }
        internal class Program
        {
            static int SoSanhPhanSo(PhanSo a, PhanSo b)
            {
                if (a.GiaTri > b.GiaTri) return 1;
                else if (a.GiaTri < b.GiaTri) return -1;
                else return 0;
            }
            static void Main(string[] args)
            {
                Console.Write("Nhap tu so cua phan so thu nhat: ");
                int tu1 = int.Parse(Console.ReadLine());
                Console.Write("Nhap mau cua phan so thu nhat: ");
                int mau1 = int.Parse(Console.ReadLine());
                PhanSo p1 = new PhanSo(tu1, mau1);

                Console.Write("Nhap tu so cua phan so thu hai: ");
                int tu2 = int.Parse(Console.ReadLine());
                Console.Write("Nhap mau so cua phan so thu hai: ");
                int mau2 = int.Parse(Console.ReadLine());
                PhanSo p2 = new PhanSo(tu2, mau2);

                Console.WriteLine($"Phan so thu nhat: {p1}");
                Console.WriteLine($"Phan so thu hai: {p2}");

                Console.WriteLine($"Tong: {p1 + p2}");
                Console.WriteLine($"Hieu: {p1 - p2}");
                Console.WriteLine($"Tich: {p1 * p2}");
                Console.WriteLine($"Thuong: {p1 / p2}");

                Console.WriteLine("Nhap so luong phan so: ");
                int n = int.Parse(Console.ReadLine());

                List<PhanSo> ds = new List<PhanSo>();

                for (int i = 0; i < n; i++)
                {
                    Console.WriteLine($"Nhap phan so thu {i + 1}: ");
                    Console.Write("  Tu so: ");
                    int tu = int.Parse(Console.ReadLine());
                    Console.Write("  Mau so: ");
                    int mau = int.Parse(Console.ReadLine());
                    ds.Add(new PhanSo(tu, mau));
                }
                PhanSo max = ds[0];
                foreach (PhanSo p in ds)
                {
                    if (p.GiaTri > max.GiaTri)
                        max = p;
                }
                Console.WriteLine($"Phan so lon nhat la: {max}");



                List<PhanSo> dskhongtrung = new List<PhanSo>();
                foreach (PhanSo p in ds)
                {
                    bool trung = false;
                    foreach (PhanSo q in dskhongtrung)
                    {
                        if (p.GiaTri == q.GiaTri)
                        {
                            trung = true;
                            break;
                        }
                    }
                    if (!trung)
                        dskhongtrung.Add(p);
                }
                dskhongtrung.Sort(SoSanhPhanSo);
                Console.WriteLine("Danh sach phan so sau khi sap xep tang dan: ");
                foreach (PhanSo p in dskhongtrung)
                {
                    Console.Write(p);
                    Console.Write(" ");
                }
            }
        }
    }
}
