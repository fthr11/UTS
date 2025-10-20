using System;

namespace TabelDataTiket
{
    class TabelTiket
    {
        public static void Tabel()
        {
            var data = InputDataTiket.InputData.data; // Mengambil data dari class InputData dan menginisialisasi menjadi data baru

            int totalTiketDewasa = data.Dewasa * 450000; // Hitung total harga tiket dewasa
            int totalTiketAnak = data.Anak * 400000; // 
            int totalHarga = totalTiketDewasa + totalTiketAnak;
            string tanggalLengkap = $"{data.Tanggal}/{data.Bulan}/{data.Tahun}";

            Console.WriteLine("====== RINCIAN TRANSAKSI ======");
            Console.WriteLine("No\tTanggal\t\tDewasa\tAnak\tTotal Harga Tiket");
            Console.WriteLine("-------------------------------------------------------------");

            Console.WriteLine(
                "{0,-3} | {1,-15} | {2,8} | {3,8} | {4,18}",
                1,
                tanggalLengkap,
                data.Dewasa,
                data.Anak,
                "Rp" + totalHarga
            );

            Console.WriteLine("-------------------------------------------------------------");
            Console.WriteLine(
                "{0,-3} | {1,-15} | {2,8} | {3,8} | {4,18}",
                "",
                "Detail Pembayaran",
                "Rp" + totalTiketDewasa,
                "Rp" + totalTiketAnak,
                "Rp" + totalHarga
            );
            Console.WriteLine("-------------------------------------------------------------");
        }
    }
}
