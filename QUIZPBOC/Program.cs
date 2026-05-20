using System.Runtime.CompilerServices;


// ABSTRACT CLASS
abstract class PesananKopi
{
    // 1. ENCAPSULATION 
    // membuat kelas PesananKopi yang memiliki atribut yang harus bersifat private
    private string namaPelanggan;
    private string nomorAntrian;
    private string menuKopi;

    // Getter Setter
    public string NamaPelanggan
    {
        get { return namaPelanggan ; }
        set { namaPelanggan = value; }
    }

    public string NomorAntrian
    {
        get { return nomorAntrian; }
        set { nomorAntrian = value; }
    }

    public string MenuKopi
    {
        get { return menuKopi; }
        set { menuKopi = value; }
    }

    // Constructor
    public PesananKopi(string nama, string no, string menu)
    {
        NamaPelanggan = nama;
        NomorAntrian = no;
        MenuKopi = menu;
    }

    // Method umum
    public void TampilInfo()
    {
        Console.WriteLine($"Nama: {NamaPelanggan} | Nomor: {NomorAntrian} | Menu: {MenuKopi}");
    }

    // ABSTRACT METHOD
    public abstract int HitungTotalBayar(int jumlahPesanan);
}

// 2. INHERITANCE
// membuat 2 kelas turunan dari PesananKopi yaitu PesananDineIn dan TakeAway
class PesananDineIn : PesananKopi
{
    public int hargaPerCup;

    public PesananDineIn(string nama, string no, string menu, int harga)
        : base(nama, no, menu)
    {
        hargaPerCup = harga;
    }

    //3. POLYMORPHISM
    // Tambahkan metode hitungTotalBayar() yang didefinisikan di kelas induk PesananKopi 
    //(sebagai metode abstrak).
    public override int HitungTotalBayar(int jumlahPesanan)
    {
        return jumlahPesanan * hargaPerCup;
    }
}

class PesananTakeAway : PesananKopi 
{
    public int hargaPerCup;
    public int biayaKemasan;

    public PesananTakeAway(string nama, string no, string menu, int harga, int kemasan)
        : base(nama, no, menu)
    {
        hargaPerCup = harga;
        biayaKemasan = kemasan;
    }

    // POLYMORPHISM
    public override int HitungTotalBayar(int jumlahPesanan)
    {
        return (jumlahPesanan * hargaPerCup) + biayaKemasan;
    }
}

class Program
{
    static void Main(string[] args)
    {
        // PesananTakeAway
        PesananTakeAway takeaway = new PesananTakeAway(
            "Rabvinna",
            "A03",
            "Matcha Latte",
            0000,
            40000
        );

        int jumlahPesanan = 2;

        // Tampilkan info
        takeaway.TampilInfo();

        // Hitung total
        int total = takeaway.HitungTotalBayar(jumlahPesanan);

        Console.WriteLine($"Total: Rp {total}"); 
       

    }
}