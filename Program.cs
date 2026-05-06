class Garasi
{
    private List<Kendaraan> daftarKendaraan = new List<Kendaraan>();
    public void TambahKendaraan(Kendaraan Kendaraan)
    {
        daftarKendaraan.Add(Kendaraan);
        Console.WriteLine($"{Kendaraan.nama} ditambahkan ke garasi ");
    }

    public void DaftarKendaraan()
    {
        Console.WriteLine(" ******** DAFTAR KENDARAAN ********");
        foreach (var i in daftarKendaraan)
        {
            i.InfoKendaraan();
        }
        Console.WriteLine($"**********************************");

    }

}
class Kendaraan 
{ 
    public string nama;
    public int kecepatan;

    public Kendaraan(string nama, int kecepatan)
    {
        this.nama = nama;
        this.kecepatan = kecepatan;
    }

    public virtual void Bergerak() 
    {
        Console.WriteLine($"{nama} bergerak dengan kecepatan {kecepatan}");
    }

    public virtual void InfoKendaraan() 
    {
        Console.WriteLine($"nama: {nama} kecepatan: {kecepatan} km/jm");
    }
}

class Darat : Kendaraan
{
    public int jumlahRoda;
    public Darat(int jumlahRoda,string nama, int kecepatan) : base(nama,kecepatan)
    {
        this.jumlahRoda = jumlahRoda;
       
    }

    public void HitungRoda() 
    {
        Console.WriteLine($"Jumlah Roda: {jumlahRoda}");
    }
    public override void Bergerak()
    {
        Console.WriteLine($"{nama} bergerak di darat dengan kecepatan {kecepatan} km/jam");
    }
}

class Air : Kendaraan 
{
    public string jenisAir;
    public Air(string jenisAir, string nama, int kecepatan) : base(nama, kecepatan)
    {
        this.jenisAir = jenisAir;
    }
    public override void Bergerak()
    {
        Console.WriteLine($"{nama} berlayar di {jenisAir} dengan kecepatan {kecepatan} km/jam");
    }

}

class Mobil : Darat
{
    public Mobil(int jumlahRoda, string nama, int kecepatan) : base(jumlahRoda, nama, kecepatan) { }

    public void Klakson()
    {
        Console.WriteLine($"{nama} Tin tin tin");
    }
    public void GasPol()
    {
        Console.WriteLine($"Brum Brum Brum");
    }
    public override void Bergerak()
    {
        Console.WriteLine($"{nama} memiliki jumlah roda {jumlahRoda} bergerak di darat dengan kecepatan {kecepatan} km/jam");
    }
    public override void InfoKendaraan()
    {
        Console.WriteLine($"Nama: {nama}, Kecepatan: {kecepatan} km/jam");
    }
}

class Motor : Darat
{
    public Motor(int jumlahRoda, string nama, int kecepatan) : base(jumlahRoda, nama, kecepatan) { }

    public void Klakson()
    {
        Console.WriteLine($"ten ten ten");
    }
    public void GasPol()
    {
        Console.WriteLine($"brom brom brom");
    }
    public override void Bergerak()
    {
        Console.WriteLine($"{nama} memiliki jumlah roda {jumlahRoda} bergerak di darat dengan kecepatan {kecepatan} km/jam");
    }
    public override void InfoKendaraan()
    {
        Console.WriteLine($"Nama: {nama}, Kecepatan: {kecepatan} km/jam");
    }
}

class Kapal : Air
{
    public Kapal(string jenisAir, string nama, int kecepatan) : base(jenisAir,nama, kecepatan) { }
    public void Berlayar()
    {
        Console.WriteLine($"{nama} dapat berlayar di {jenisAir} dengan kecepatan {kecepatan} km/jam");
    }
    public void Dayung()
    {
        Console.WriteLine($"{nama} dapat di dayung di {jenisAir} dengan kecepatan {kecepatan} km/jam");
    }
    public override void Bergerak()
    {
        Console.WriteLine($"Kapal {nama} dapat bergerak di {jenisAir} dengan kecepatan {kecepatan} km/jam");
    }
    public override void InfoKendaraan()
    {
        Console.WriteLine($"Nama: {nama}, Kecepatan: {kecepatan} km/jam");
    }

}

class Perahu : Air
{
    public Perahu(string jenisAir, string nama, int kecepatan) : base(jenisAir, nama, kecepatan) { }
    public void Berlayar()
    {
        Console.WriteLine($"Perahu {nama} dapat berlayar di {jenisAir} dengan kecepatan {kecepatan} km/jam");
    }
    public void Dayung()
    {
        Console.WriteLine($"Perahu {nama} dapat di dayung di {jenisAir} dengan kecepatan {kecepatan} km/jam");
    }
    public override void Bergerak()
    {
        Console.WriteLine($"Perahu {nama} dapat bergerak di {jenisAir} dengan kecepatan {kecepatan} km/jam");
    }
    public override void InfoKendaraan()
    {
        Console.WriteLine($"Nama: {nama}, Kecepatan: {kecepatan} km/jam");
    }

}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine($" ================= SISTEM GARASI ================= ");

        Garasi garasi1 = new Garasi();
        Mobil mobil1 = new Mobil(4, "Mitsubishi Xpander", 170);
        Motor motor1 = new Motor(2, "Grand Filano", 100);
        Kapal kapal1 = new Kapal("Laut", "Feri", 37);
        Perahu perahu1 = new Perahu("Danau", "Aquaholic", 60);
         
        garasi1.TambahKendaraan(mobil1);
        garasi1.TambahKendaraan(motor1);
        garasi1.TambahKendaraan(kapal1);
        garasi1.TambahKendaraan(perahu1);
        garasi1.DaftarKendaraan();
        //Kendaraan kendaraan1 = new Kendaraan("Mitsubishi Xpander", 170);
        //Kendaraan kendaraan2 = new Kendaraan("Grand Filano", 100);

        //Soal1
        mobil1.Bergerak();
        kapal1.Bergerak();

        //soal2
        mobil1.Klakson();

        //soal3
        //kendaraan1.InfoKendaraan();
        //kendaraan1.InfoKendaraan();
        mobil1.InfoKendaraan();
        mobil1.HitungRoda();

        //soal4
        perahu1.Dayung();

        //soal5
        Kendaraan kendaraanRef = new Motor(2, "Grand Filano", 100);
        kendaraanRef.Bergerak();

    }

}