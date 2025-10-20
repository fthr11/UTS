using System;

namespace LaporanKeuangan
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("TIKET ONLINE PREMIUM SAFARI SIANG + PANDA (FOREIGN)");
            Console.WriteLine("---------------------------------------------------");
            Console.WriteLine("Harga Tiket Dewasa : Rp 450.000");
            Console.WriteLine("Harga Tiket Anak-anak : Rp 400.000");
            Console.WriteLine("---------------------------------------------------");

            InputDataTiket.InputData.Input();

            TabelDataTiket.TabelTiket.Tabel();

            Console.WriteLine("Tekan ENTER untuk membayar");
            Console.ReadLine();
            Console.WriteLine("Pembayaran Berhasil, Terima Kasih!");
            
        }
    }
}