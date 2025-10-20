using System;

namespace InputDataTiket
{
    class InputData
    {
        // Penggunaan struct untuk menampung data yang diinputkan user
        public struct Data
        {
            public string Tanggal, Bulan, Tahun, Email, Nama;
            public int Dewasa;
            public int Anak;
        }
        public static Data data = new Data(); // Variabel untuk menampung data dari struct Data yang telah diinputkan agar bisa di akses di function lain
        public static void Input()
        {
            Console.Write("Masukkan Tanggal (DD): ");
            data.Tanggal = Console.ReadLine() ?? string.Empty;
            Console.Write("Masukkan Bulan (MM): ");
            data.Bulan = Console.ReadLine() ?? string.Empty;
            Console.Write("Masukkan Tahun (YYYY): ");
            data.Tahun = Console.ReadLine() ?? string.Empty;
            Console.Write("Masukkan Email: ");
            data.Email = Console.ReadLine() ?? string.Empty;
            Console.Write("Masukkan Nama: ");
            data.Nama = Console.ReadLine() ?? string.Empty;
            Console.Write("Masukkan Jumlah Tiket Dewasa: ");
            data.Dewasa = Convert.ToInt32(Console.ReadLine());
            Console.Write("Masukkan Jumlah Tiket Anak(1-5 tahun): ");
            data.Anak = Convert.ToInt32(Console.ReadLine());
        }
    }
}
