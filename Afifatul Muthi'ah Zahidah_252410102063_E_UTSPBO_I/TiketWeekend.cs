using System;

public class TiketWeekend : TiketWisata
{
    public double hargaMasuk;
    public double biayaTerusanWahana;


    public TiketWeekend(double hargaMasuk, double biayaTerusanWahana)
    {
        this.hargaMasuk = 20000;
        this.biayaTerusanWahana = 10000 ;
        string namaPengunjung int idTiket string wahanaUtama double biayaTerusanWahana = base TiketWisata(namaPengunjung, idTiket, wahanaUtama);
    }

    public override void hitungTotalTiket()
    {
        total = (idTiket.hargaMasuk) + biayaTerusanWahana;
        Console.WriteLine($"Total Tiket: {total}");

    }

}