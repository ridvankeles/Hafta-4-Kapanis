using System;

namespace TeknolojiMagazasi
{
    // Base abstract class
    abstract class BaseMakine
    {
        public DateTime UretimTarihi { get; private set; }   // Nesne oluşturulduğunda otomatik atanacak
        public string SeriNo { get; set; }
        public string Ad { get; set; }
        public string Aciklama { get; set; }
        public string IsletimSistemi { get; set; }

        public BaseMakine()
        {
            UretimTarihi = DateTime.Now; // Constructor çağrıldığında otomatik tarih atanır
        }

        // Ortak bilgileri yazdıran metot
        public virtual void BilgileriYazdir()
        {
            Console.WriteLine($"Üretim Tarihi: {UretimTarihi}");
            Console.WriteLine($"Seri No: {SeriNo}");
            Console.WriteLine($"Ad: {Ad}");
            Console.WriteLine($"Açıklama: {Aciklama}");
            Console.WriteLine($"İşletim Sistemi: {IsletimSistemi}");
        }

        // Abstract metot -> alt sınıflar override etmek zorunda
        public abstract void UrunAdiGetir();
    }

    // Telefon sınıfı
    class Telefon : BaseMakine
    {
        public bool TrLisansliMi { get; set; }

        public override void BilgileriYazdir()
        {
            base.BilgileriYazdir(); // Base bilgileri yazdır
            Console.WriteLine($"TR Lisanslı: {(TrLisansliMi ? "Evet" : "Hayır")}");
        }

        public override void UrunAdiGetir()
        {
            Console.WriteLine($"Telefonunuzun adı ---> {Ad}");
        }
    }

    // Bilgisayar sınıfı
    class Bilgisayar : BaseMakine
    {
        private int usbGirisSayisi;

        public int UsbGirisSayisi
        {
            get { return usbGirisSayisi; }
            set
            {
                if (value == 2 || value == 4)
                    usbGirisSayisi = value;
                else
                {
                    Console.WriteLine("Hatalı giriş! USB sayısı sadece 2 veya 4 olabilir. -1 değeri atandı.");
                    usbGirisSayisi = -1;
                }
            }
        }

        public bool BluetoothVarMi { get; set; }

        public override void BilgileriYazdir()
        {
            base.BilgileriYazdir(); // Base bilgileri yazdır
            Console.WriteLine($"USB Giriş Sayısı: {UsbGirisSayisi}");
            Console.WriteLine($"Bluetooth: {(BluetoothVarMi ? "Var" : "Yok")}");
        }

        public override void UrunAdiGetir()
        {
            Console.WriteLine($"Bilgisayarınızın adı ---> {Ad}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            bool devam = true;

            while (devam)
            {
                Console.WriteLine("\n--- Teknoloji Mağazası ---");
                Console.WriteLine("Telefon üretmek için 1'e, Bilgisayar üretmek için 2'ye basınız.");
                string secim = Console.ReadLine();

                BaseMakine urun = null;

                if (secim == "1")
                {
                    urun = new Telefon();

                    Console.Write("Seri No: ");
                    urun.SeriNo = Console.ReadLine();

                    Console.Write("Ad: ");
                    urun.Ad = Console.ReadLine();

                    Console.Write("Açıklama: ");
                    urun.Aciklama = Console.ReadLine();

                    Console.Write("İşletim Sistemi: ");
                    urun.IsletimSistemi = Console.ReadLine();

                    Console.Write("TR Lisanslı mı? (e/h): ");
                    ((Telefon)urun).TrLisansliMi = Console.ReadLine().ToLower() == "e";
                }
                else if (secim == "2")
                {
                    urun = new Bilgisayar();

                    Console.Write("Seri No: ");
                    urun.SeriNo = Console.ReadLine();

                    Console.Write("Ad: ");
                    urun.Ad = Console.ReadLine();

                    Console.Write("Açıklama: ");
                    urun.Aciklama = Console.ReadLine();

                    Console.Write("İşletim Sistemi: ");
                    urun.IsletimSistemi = Console.ReadLine();

                    Console.Write("USB Giriş Sayısı (2 veya 4): ");
                    ((Bilgisayar)urun).UsbGirisSayisi = int.Parse(Console.ReadLine());

                    Console.Write("Bluetooth var mı? (e/h): ");
                    ((Bilgisayar)urun).BluetoothVarMi = Console.ReadLine().ToLower() == "e";
                }
                else
                {
                    Console.WriteLine("Geçersiz seçim!");
                    continue;
                }

                Console.WriteLine("\n--- Ürün Bilgileri ---");
                urun.BilgileriYazdir();
                urun.UrunAdiGetir();

                Console.WriteLine("\nÜrün başarıyla üretildi ✅");
                Console.Write("Başka ürün üretmek ister misiniz? (e/h): ");
                devam = Console.ReadLine().ToLower() == "e";
            }

            Console.WriteLine("\nİyi günler dileriz 👋");
        }
    }
}
