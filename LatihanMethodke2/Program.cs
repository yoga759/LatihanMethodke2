//beli 5 item = 50000
//beli 10 item = 75000

using System;
using System.Threading.Channels;




class Program
{
    static int HitungDiskon(int jumlahItem)
    {
        if (jumlahItem >= 10)
        {
            return 75000;
        }
        else if (jumlahItem >= 5)
        {
            return 50000;
        }
        else
        {
            return 0;
        }
    }

    static int HitungTotalBayar(int jumlahItem, int hargaItem)
    {
        int totalHarga = jumlahItem * hargaItem;
        int diskon = HitungDiskon(jumlahItem);
        int totalBayar = totalHarga - diskon;

        return totalBayar;
    }


    static void Main(string[] args)
    {
        Console.WriteLine("-- SELAMAT DATANG DI KASIR --");
        Console.Write("Silakan masukkan jumlah item: ");
        int jumlahItem = Convert.ToInt32(Console.ReadLine());

        Console.Write("Silakan masukkan harga per item: ");
        int hargaItem = Convert.ToInt32(Console.ReadLine());

        int diskon = HitungDiskon(jumlahItem);
        int totalBayar = HitungTotalBayar(jumlahItem, hargaItem);

        Console.WriteLine("=== STRUK BELANJA ===");
        Console.WriteLine("Jumlah Item    : " + jumlahItem);
        Console.WriteLine("Harga per Item : Rp " + hargaItem);
        Console.WriteLine("Total Harga    : Rp " + (jumlahItem * hargaItem));
        Console.WriteLine("Diskon         : Rp " + diskon);
        Console.WriteLine("Total Bayar    : Rp " + totalBayar);

        Console.ReadKey();
    }
}