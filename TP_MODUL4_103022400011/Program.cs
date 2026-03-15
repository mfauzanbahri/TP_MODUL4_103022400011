using System;
using System.Collections.Generic;

namespace TP_MODUL4_103022400011
{
    // ==========================================
    // BAGIAN C: IMPLEMENTASI TABLE DRIVEN
    // ==========================================
    public class KodePos
    {
        public static string getKodePos(string kelurahan)
        {
            Dictionary<string, string> tabelKodePos = new Dictionary<string, string>()
            {
                {"Batununggal", "40266"},
                {"Kujangsari", "40287"},
                {"Mengger", "40267"},
                {"Wates", "40256"},
                {"Cijaura", "40287"},
                {"Jatisari", "40286"},
                {"Margasari", "40286"},
                {"Sekejati", "40286"},
                {"Kebonwaru", "40272"},
                {"Maleer", "40274"}
            };

            // Case-insensitive agar input user lebih fleksibel
            foreach (var item in tabelKodePos)
            {
                if (item.Key.Equals(kelurahan, StringComparison.OrdinalIgnoreCase))
                {
                    return item.Value;
                }
            }

            return "Kelurahan tidak ditemukan";
        }
    }

    // ==========================================
    // BAGIAN E: IMPLEMENTASI STATE-BASED
    // ==========================================
    public class DoorMachine
    {
        // 1. Mendefinisikan enum untuk State
        public enum State { Terkunci, Terbuka };
        private State currentState;

        public DoorMachine()
        {
            // 2. Asumsi state awal adalah terkunci
            currentState = State.Terkunci;

            // 3. Menampilkan pesan saat masuk ke state Terkunci
            Console.WriteLine("Pintu terkunci");
        }

        public void KunciPintu()
        {
            currentState = State.Terkunci;
            Console.WriteLine("Pintu terkunci");
        }

        public void BukaPintu()
        {
            // 4. Menampilkan pesan saat masuk ke state Terbuka
            currentState = State.Terbuka;
            Console.WriteLine("Pintu tidak terkunci");
        }
    }

    // ==========================================
    // PROGRAM UTAMA (MAIN)
    // ==========================================
    class Program
    {
        static void Main(string[] args)
        {
            // --- PENGUJIAN TABLE DRIVEN ---
            Console.WriteLine("=== PROGRAM PENCARIAN KODE POS ===");
            Console.Write("Masukkan nama kelurahan: ");
            string inputKelurahan = Console.ReadLine();
            string hasilKodePos = KodePos.getKodePos(inputKelurahan);
            Console.WriteLine($"Kode Pos untuk {inputKelurahan} adalah: {hasilKodePos}");

            Console.WriteLine("\n-----------------------------------\n");

            // --- 5. MENSIMULASI PERUBAHAN STATE DOOR MACHINE ---
            Console.WriteLine("=== SIMULASI DOOR MACHINE ===");

            // Instansiasi awal (Otomatis mencetak state awal: Pintu terkunci)
            Console.WriteLine("[State Awal]");
            DoorMachine pintu = new DoorMachine();

            // Mensimulasikan panah transisi dari Terkunci -> Terbuka
            Console.WriteLine("\n[Aksi: BukaPintu]");
            pintu.BukaPintu();

            // Mensimulasikan panah melingkar (Loop) di state Terbuka
            Console.WriteLine("\n[Aksi: BukaPintu (Lagi)]");
            pintu.BukaPintu();

            // Mensimulasikan panah transisi dari Terbuka -> Terkunci
            Console.WriteLine("\n[Aksi: KunciPintu]");
            pintu.KunciPintu();

            // Mensimulasikan panah melingkar (Loop) di state Terkunci
            Console.WriteLine("\n[Aksi: KunciPintu (Lagi)]");
            pintu.KunciPintu();

            Console.WriteLine("\nTekan Enter untuk keluar...");
            Console.ReadLine();
        }
    }
}