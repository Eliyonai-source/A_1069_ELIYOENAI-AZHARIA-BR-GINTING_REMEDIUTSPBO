using System;
using System.Collections.Generic;

namespace OOPRideApp
{
    abstract class PesananTransportasi
    {
        public string NamaPenumpang { get; set; }
        public string IdPesanan { get; set; }
        public string LokasiTujuan { get; set; }

        private List<RiwayatPerjalanan> daftarRiwayat;

        public PesananTransportasi()
        {
            daftarRiwayat = new List<RiwayatPerjalanan>();
        }

        public abstract double HitungTarif(double jarakKm);

        public void TampilInfo()
        {
            Console.WriteLine($"Nama: {NamaPenumpang} | ID: {IdPesanan} | Tujuan: {LokasiTujuan}");
        }

        public void TambahPerjalanan(string jenisLayanan, double jarakKm, string tanggalPesan)
        {
            RiwayatPerjalanan riwayat = new RiwayatPerjalanan(jenisLayanan, jarakKm, tanggalPesan);
            daftarRiwayat.Add(riwayat);
        }

        public void CetakRiwayat()
        {
            int nomor = 1;
            foreach (var r in daftarRiwayat)
            {
                Console.WriteLine($"{nomor}. {r.JenisLayanan} {r.JarakKm} km | {r.TanggalPesan}");
                nomor++;
            }
        }
    }

    
    class RiwayatPerjalanan
    {
        public string JenisLayanan { get; set; }
        public double JarakKm { get; set; }
        public string TanggalPesan { get; set; }

        public RiwayatPerjalanan(string jenisLayanan, double jarakKm, string tanggalPesan)
        {
            JenisLayanan = jenisLayanan;
            JarakKm = jarakKm;
            TanggalPesan = tanggalPesan;
        }
    }
    class LayananMotor : PesananTransportasi
    {
        private double tarifPerKm;

        public LayananMotor(string namaPenumpang, string idPesanan, string lokasiTujuan, double tarifPerKm)
        {
            this.NamaPenumpang = namaPenumpang;
            this.IdPesanan = idPesanan;
            this.LokasiTujuan = lokasiTujuan;
            this.tarifPerKm = tarifPerKm;
        }

        public override double HitungTarif(double jarakKm)
        {
            return jarakKm * tarifPerKm;
        }
    }

   
    class LayananMobil : PesananTransportasi
    {
        private double tarifPerKm;
        private double biayaTol;

        public LayananMobil(string namaPenumpang, string idPesanan, string lokasiTujuan, double tarifPerKm, double biayaTol)
        {
            this.NamaPenumpang = namaPenumpang;
            this.IdPesanan = idPesanan;
            this.LokasiTujuan = lokasiTujuan;
            this.tarifPerKm = tarifPerKm;
            this.biayaTol = biayaTol;
        }

        public override double HitungTarif(double jarakKm)
        {
            return (jarakKm * tarifPerKm) + biayaTol;
        }
    }

    
    class Program
    {
        static void Main(string[] args)
        {
            double jarakTempuh = 10;
            double tarifMobilPerKm = 6000;
            double biayaTol = 5000;

            
            PesananTransportasi pesananMobil = new LayananMobil("Budi", "TRX01", "Stasiun", tarifMobilPerKm, biayaTol);

            double totalTarif = pesananMobil.HitungTarif(jarakTempuh);
            pesananMobil.TambahPerjalanan("Mobil", jarakTempuh, "10-10-2025");

            pesananMobil.TampilInfo();
            Console.WriteLine($"Total: Rp {totalTarif}");
            pesananMobil.CetakRiwayat();
        }
    }
}
