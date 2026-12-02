// Nama: ALVIN SUTEJA   
// Kelas: 12.4
// Nomor Absen: 01

using System;

class Program
{
    static string[] gudang = { "", "", "", "", "", "", "", "" };

    // Menghitung jumlah slot gudang yang masih kosong
    static int HitungSlotKosong()
    {
        int jumlah = 0;

        for (int i = 0; i < gudang.Length; i++)
        {
            if (gudang[i] == "")
            {
                jumlah++;
            }
        }

        return jumlah;
    }

    // 1.b Informasi slot gudang yang kosong (menampilkan indeks slot yang masih kosong)
    static void InfoSlotKosong()
    {
        int jumlahKosong = HitungSlotKosong();

        if (jumlahKosong == 0)
        {
            Console.WriteLine("Info slot: tidak ada slot kosong (gudang penuh).");
            return;
        }

        string daftarIndeks = "";

        for (int i = 0; i < gudang.Length; i++)
        {
            if (gudang[i] == "")
            {
                if (daftarIndeks != "")
                {
                    daftarIndeks += ", ";
                }
                daftarIndeks += i;
            }
        }

        Console.WriteLine("Info slot: " + jumlahKosong + " slot kosong (indeks: " + daftarIndeks + ").");
    }

    // 1. Method barang masuk
    static void BarangMasuk(string namaBarang)
    {
        // 1.a Pengecekan nama barang tidak boleh kosong ("")
        if (string.IsNullOrWhiteSpace(namaBarang))
        {
            Console.WriteLine("Barang tidak masuk, nama barang tidak boleh kosong!");
            return;
        }

        for (int i = 0; i < gudang.Length; i++)
        {
            if (gudang[i] == "")
            {
                gudang[i] = namaBarang;
                Console.WriteLine(namaBarang + " berhasil masuk gudang (slot indeks " + i + ").");

                // 1.b Informasi slot gudang yang kosong
                InfoSlotKosong();
                return;
            }
        }

        Console.WriteLine(namaBarang + " tidak masuk, karena gudang penuh!");

        // 1.b Informasi slot gudang yang kosong
        InfoSlotKosong();
    }

    // 2. Method barang keluar (FIFO)
    static void BarangKeluar()
    {
        // Cek apakah gudang kosong
        if (gudang[0] == "")
        {
            Console.WriteLine("Gudang kosong, tidak ada barang yang bisa keluar!");
            Console.WriteLine("Jumlah slot kosong: " + HitungSlotKosong() + " dari " + gudang.Length);
            return;
        }

        // Barang pertama keluar dari gudang
        Console.WriteLine(gudang[0] + " keluar dari gudang.");

        // Geser semua barang ke kiri
        for (int i = 0; i < gudang.Length - 1; i++)
        {
            gudang[i] = gudang[i + 1];
        }

        // Kosongkan indeks terakhir
        gudang[gudang.Length - 1] = "";

        // 2.a Informasi jumlah slot gudang yang kosong
        Console.WriteLine("Jumlah slot kosong: " + HitungSlotKosong() + " dari " + gudang.Length);

        // 2.b Informasi barang yang akan keluar selanjutnya
        if (gudang[0] == "")
        {
            Console.WriteLine("Barang keluar selanjutnya: - (gudang sudah kosong)");
        }
        else
        {
            Console.WriteLine("Barang keluar selanjutnya: " + gudang[0]);
        }
    }

    // pake ini kalo mau langsung contoh:
    // BarangKeluar(3) -> barang keluar 3 kali
    //static void BarangKeluar(int jumlah)
    //{
    //    for (int i = 0; i < jumlah; i++)
    //    {
    //        BarangKeluar();
    //    }
    //}

    // 3. Method menampilkan seluruh isi gudang
    static void TampilkanIsiArray()
    {
        bool apakahGudangKosong = true;

        Console.WriteLine("\nIsi Gudang:");

        for (int i = 0; i < gudang.Length; i++)
        {
            // 3.b Jika gudangnya terisi sebagian tampilkan elemen yang ada isinya saja
            if (gudang[i] != "")
            {
                Console.WriteLine("Indeks " + i + ": " + gudang[i]);
                apakahGudangKosong = false;
            }
        }

        // 3.a Jika gudang kosong, tampilkan informasi “gudang kosong”
        if (apakahGudangKosong)
        {
            Console.WriteLine("Gudang kosong");
        }
    }


    static void Main()
    {
        // 1
        Console.WriteLine("\n12 september 2026");
        TampilkanIsiArray();

        // 2  
        Console.WriteLine("\n13 september 2026");
        BarangMasuk("Beras");
        BarangMasuk("Susu");
        BarangMasuk("Biskuit");
        BarangMasuk("Coklat");
        BarangMasuk("Kopi");

        // 3
        Console.WriteLine("\n14 september 2026");
        TampilkanIsiArray();

        // 4
        Console.WriteLine("\n15 september 2026");
        BarangKeluar();
        BarangKeluar();
        BarangKeluar();

        // 5
        Console.WriteLine("\n16 september 2026");
        BarangMasuk("keju");
        BarangMasuk("keripik");
        BarangMasuk("kopi");
        BarangMasuk("roti");
        BarangMasuk("biskuit");
        BarangMasuk("yogurt");

        // 6 
        Console.WriteLine("\n17 september 2026");
        TampilkanIsiArray();

        // 7
        Console.WriteLine("\n18 september 2026");
        BarangKeluar();
        BarangKeluar();
        BarangMasuk("Beras");
        BarangMasuk("Susu");
        BarangMasuk("Biskuit");

        // 8
        Console.WriteLine("\nBarang yang akan keluar selanjutnya: " + gudang[0]);
    }
}