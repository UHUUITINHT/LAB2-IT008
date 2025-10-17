using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai5
{
    class KHUDAT
    {
        public string DiaDiem { get; set; }
        public double GiaBan { get; set; }
        public double DienTich { get; set; }
        public KHUDAT() { }

        public KHUDAT(string diadiem, double giaban, double dientich)
        {
            DiaDiem = diadiem;
            GiaBan = giaban;
            DienTich = dientich;
        }
        public virtual void Nhap()
        {
            Console.Write("Nhap dia diem: ");
            DiaDiem = Console.ReadLine();

            Console.Write("Nhap gia ban (VND): ");
            GiaBan = double.Parse(Console.ReadLine());

            Console.Write("Nhap dien tich (m^2): ");
            DienTich = double.Parse(Console.ReadLine());
        }
        public virtual void Xuat()
        {
            Console.WriteLine($"[Khu dat] Dia diem: {DiaDiem}, Gia ban: {GiaBan} VND, Dien tich: {DienTich} m^2 ");
        }
    }
    class NHAPHO : KHUDAT
    {
        public int NamXayDung { get; set; }
        public int SoTang { get; set; }

        public NHAPHO() { }
        public NHAPHO(string diadiem, double giaban, double dientich, int namxaydung, int sotang) : base(diadiem, giaban, dientich)
        {
            NamXayDung = namxaydung;
            SoTang = sotang;
        }
        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap nam xay dung: ");
            NamXayDung = int.Parse(Console.ReadLine());
            Console.Write("Nhap so tang: ");
            SoTang = int.Parse(Console.ReadLine());
        }

        public override void Xuat()
        {
            Console.WriteLine($"[Nha pho] Dia diem: {DiaDiem}, Gia ban: {GiaBan} VND, Dien tich: {DienTich} m^2, Nam xay dung: {NamXayDung}, So tang: {SoTang}");

        }
    }
    class CHUNGCU : KHUDAT
    {
        public int Tang { get; set; }
        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap tang: ");
            Tang = int.Parse(Console.ReadLine());
        }
        public override void Xuat()
        {
            Console.WriteLine($"[Chung cu] Dia diem: {DiaDiem}, Gia ban: {GiaBan}, Dien tich: {DienTich}, Tang: {Tang}");
        }

    }

    internal class Program
    {
        static void NhapDanhSach(List<KHUDAT> ds)
        {
            Console.Write("Nhap so luong tai san: ");
            int sl = int.Parse(Console.ReadLine());
            for (int i = 0; i < sl; i++)
            {

                Console.Write("Chon loai (1. Khu dat, 2. Nha pho, 3. Chung cu): ");
                int loai = int.Parse(Console.ReadLine());
                KHUDAT item = null;

                switch (loai)
                {
                    case 1: item = new KHUDAT(); break;
                    case 2: item = new NHAPHO(); break;
                    case 3: item = new CHUNGCU(); break;
                    default:
                        Console.WriteLine("Lua chon khong hop le, bo qua tai san nay!");
                        continue;
                }
                item.Nhap();
                ds.Add(item);
                Console.WriteLine("Da them thanh cong!");
            }

        }
        static void XuatDanhSach(List<KHUDAT> ds)
        {
            Console.WriteLine("=== DANH SACH ===");
            foreach (var x in ds)
                x.Xuat();
        }

        static void TongGiaTheoLoai(List<KHUDAT> ds)
        {
            double tongKHUDAT = 0;
            double tongNHAPHO = 0;
            double tongCHUNGCU = 0;
            foreach (var y in ds)
            {
                if (y is NHAPHO)
                    tongNHAPHO += y.GiaBan;
                else if (y is CHUNGCU)
                    tongCHUNGCU += y.GiaBan;
                else
                    tongKHUDAT += y.GiaBan;
            }
            Console.WriteLine($"Tong gia ban khu dat: {tongKHUDAT} VND");
            Console.WriteLine($"Tong gia ban nha pho: {tongNHAPHO} VND");
            Console.WriteLine($"Tong gia ban chung cu: {tongCHUNGCU} VND");


        }
        static void XuatDanhSachDatBiet(List<KHUDAT> ds)
        {
            Console.WriteLine("=== DANH SACH DAC BIET ===");
            bool kq = false;
            foreach (var item in ds)
            {
                if (item is KHUDAT && item.GetType() == typeof(KHUDAT) && item.DienTich > 100)
                {
                    item.Xuat();
                    kq = true;
                }
                else if (item is NHAPHO)
                {
                    NHAPHO np = (NHAPHO)item;
                    if (np.DienTich > 60 && np.NamXayDung >= 2019)
                    {
                        np.Xuat();
                        kq = true;
                    }
                }
            }
            if (!kq)
                Console.WriteLine("Khong co tai san nao thoa man dieu kien!");
        }
        static void TimKiem(List<KHUDAT> ds)
        {
            Console.WriteLine("Nhap dia diem can tim: ");

            string diadiemTK = Console.ReadLine();
            if (diadiemTK == null)
                diadiemTK = "";
            diadiemTK = diadiemTK.ToLower();
            Console.Write("Nhap gia toi da: ");
            double giaTK = double.Parse(Console.ReadLine());
            Console.Write("Nhap dien tich toi thieu: ");
            double dientichTK = double.Parse(Console.ReadLine());
            bool cokq = false;
            Console.WriteLine("=== KET QUA TIM KIEM ===");
            foreach (var item in ds)
            {
                if (!(item is NHAPHO) && !(item is CHUNGCU))
                    continue;
                string diadiemitem = item.DiaDiem ?? "";
                if (!diadiemitem.ToLower().Contains(diadiemTK))
                    continue;
                if (item.GiaBan > giaTK)
                    continue;
                if (item.DienTich < dientichTK)
                    continue;
                item.Xuat();
                cokq = true;

            }
            if (!cokq)
                Console.WriteLine("Khong tim thay tai san phu hop!");
        }
        static void Main(string[] args)
        {
            List<KHUDAT> danhsach = new List<KHUDAT>();

            while (true)
            {
                Console.WriteLine("===== MENU =====");
                Console.WriteLine("1. Nhap danh sach khu dat/ nha pho/ chung cu");
                Console.WriteLine("2. Xuat danh sach");
                Console.WriteLine("3. Tinh tong gia ban cho tung loai");
                Console.WriteLine("4. Xuat danh sach dac biet");
                Console.WriteLine("5. Tim kiem theo dia diem, gia, dien tich");
                Console.WriteLine("0. Thoat");
                Console.Write("Chon chuc nang: ");
                int chon = int.Parse(Console.ReadLine());
                switch (chon)
                {
                    case 1:
                        NhapDanhSach(danhsach);
                        break;
                    case 2:
                        XuatDanhSach(danhsach);
                        break;
                    case 3:
                        TongGiaTheoLoai(danhsach);
                        break;
                    case 4:
                        XuatDanhSachDatBiet(danhsach);
                        break;
                    case 5:
                        TimKiem(danhsach);
                        break;
                    case 0:
                        return;
                }


            }

        }
    }
}
