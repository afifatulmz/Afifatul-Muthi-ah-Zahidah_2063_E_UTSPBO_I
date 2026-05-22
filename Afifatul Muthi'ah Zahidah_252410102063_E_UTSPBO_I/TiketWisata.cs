using System;

public class TiketWisata
{
    public string namaPengunjung;
    public int idTiket;
    public string wahanaUtama;

    public TiketWisata(string namaPengunjung, int idTiket, string wahanaUtama)
    {
        this.namaPengunjung = namaPengunjung;
        this.idTiket = idTiket;
        this.wahanaUtama = wahanaUtama;
    }

    public void tampilInfo()
    {
        Console.WriteLine($"Pengunjung: {namaPengunjung}, TIKET: {idTiket}, Wahana: {wahanaUtama}");

    }

    public virtual void hitungTotalTiket()
    {
        Console.WriteLine($"Menghitung total tiket");
    }

}
