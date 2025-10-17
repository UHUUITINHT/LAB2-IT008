using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Write("Nhap duong dan thu muc: ");
            string path = Console.ReadLine();
            if (Directory.Exists(path))
            {
                Console.WriteLine("Noi dung cua thu muc la:");
                LietKeThuMucVaTapTin(path, 0);
            }
            else
            {
                Console.WriteLine("Duong dan khong ton tai!");
            }

        }
        static void LietKeThuMucVaTapTin(string path, int level)
        {
            string indent = new string(' ', level * 2);
            try
            {
                string[] directories = Directory.GetDirectories(path);
                foreach (string dir in directories)
                {
                    Console.WriteLine($"{indent}[+] {Path.GetFileName(dir)}");
                    LietKeThuMucVaTapTin(dir, level + 1);
                }

                string[] files = Directory.GetFiles(path);
                foreach (string file in files)
                {
                    Console.WriteLine($"{indent}- {Path.GetFileName(file)}");
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"{indent} - Khong co quyen truy cap: {path}");
            }
        }
    }
}
