using LabirentOyunu.Modeller;
using LabirentOyunu.Yoneticiler;
using System;

namespace oopprojesi
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.CursorVisible = false;
            SkorYoneticisi skorYonetici = new SkorYoneticisi();

            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("===============================");
                Console.WriteLine("    LABİRENT KAÇIŞ OYUNU       ");
                Console.WriteLine("===============================\n");
                Console.ResetColor();

                Console.WriteLine("1. Oyunu Oyna");
                Console.WriteLine("2. Geçmiş Skorları Görüntüle");
                Console.WriteLine("3. Son Skoru Güncelle");
                Console.WriteLine("4. Skor Geçmişini Temizle");
                Console.WriteLine("5. Çıkış\n");
                Console.Write("Lütfen yapmak istediğiniz işlemi seçin (1-5): ");

                string secim = Console.ReadLine();

                if (secim == "1")
                {
                    OyunuOyna(skorYonetici);
                }
                else if (secim == "2")
                {
                    Console.Clear();
                    skorYonetici.SkorlariOku();
                    Console.WriteLine("\nMenüye dönmek için herhangi bir tuşa basın...");
                    Console.ReadKey(true);
                }
                else if (secim == "3")
                {
                    Console.Clear();
                    Console.Write("Lütfen son oyununuz için yepyeni bir skor girin: ");
                    string input = Console.ReadLine();

                    if (int.TryParse(input, out int yeniSkor))
                    {
                        skorYonetici.SonSkoruGuncelle(yeniSkor);
                    }
                    else
                    {
                        Console.WriteLine("Hata: Lütfen geçerli bir sayı giriniz!");
                    }
                    Console.WriteLine("\nMenüye dönmek için herhangi bir tuşa basın...");
                    Console.ReadKey(true);
                }
                else if (secim == "4")
                {
                    Console.Clear();
                    skorYonetici.SkorlariSil();
                    Console.WriteLine("\nMenüye dönmek için herhangi bir tuşa basın...");
                    Console.ReadKey(true);
                }
                else if (secim == "5")
                {
                    Console.Clear();
                    Console.WriteLine("Oyundan çıkılıyor... Oynadığınız için teşekkürler!");
                    break;
                }
            }
        }

        
        static void OyunuOyna(SkorYoneticisi skorYonetici)
        {
            Harita yonetici = new Harita();
            Karakter player = new Karakter(1, 1);
            Dusman enemy = new Dusman(68, 18);

            int skor = 0;
            Esya altin1 = new Esya(10, 5);
            Esya altin2 = new Esya(35, 10);
            Esya altin3 = new Esya(60, 15);

            while (true)
            {
                Console.Clear();
                yonetici.HaritaCiz();
                player.Ciz();
                enemy.Ciz();
                altin1.Ciz();
                altin2.Ciz();
                altin3.Ciz();

                Console.SetCursorPosition(0, 21);
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("Skor: " + skor + "   ");
                Console.ResetColor();

                if (player.X == enemy.X && player.Y == enemy.Y)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.SetCursorPosition(20, 10);
                    Console.WriteLine("YAKALANDIN! OYUN BİTTİ.");
                    Console.SetCursorPosition(20, 11);
                    Console.WriteLine("Final Skorun: " + skor);
                    Console.ResetColor();

                    skorYonetici.SkorKaydet(skor);

                    Console.WriteLine("\nAna menüye dönmek için bir tuşa basın...");
                    Console.ReadKey(true);
                    break;
                }

                if (skor == 30)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.SetCursorPosition(15, 10);
                    Console.WriteLine("TEBRİKLER! TÜM ALTINLARI TOPLADIN VE KAZANDIN!");
                    Console.SetCursorPosition(15, 11);
                    Console.WriteLine("Final Skorun: " + skor);
                    Console.ResetColor();

                    skorYonetici.SkorKaydet(skor);

                    Console.WriteLine("\nAna menüye dönmek için bir tuşa basın...");
                    Console.ReadKey(true);
                    break;
                }

                ConsoleKeyInfo tus = Console.ReadKey(true);

                if ((tus.Key == ConsoleKey.W || tus.Key == ConsoleKey.UpArrow) && yonetici.GecerliHamleMi(player.X, player.Y - 1))
                    player.HareketEt(0, -1);
                else if ((tus.Key == ConsoleKey.S || tus.Key == ConsoleKey.DownArrow) && yonetici.GecerliHamleMi(player.X, player.Y + 1))
                    player.HareketEt(0, 1);
                else if ((tus.Key == ConsoleKey.A || tus.Key == ConsoleKey.LeftArrow) && yonetici.GecerliHamleMi(player.X - 1, player.Y))
                    player.HareketEt(-1, 0);
                else if ((tus.Key == ConsoleKey.D || tus.Key == ConsoleKey.RightArrow) && yonetici.GecerliHamleMi(player.X + 1, player.Y))
                    player.HareketEt(1, 0);
                else if (tus.Key == ConsoleKey.Escape)
                    break;

                enemy.TakipEt(player, yonetici);

                if (player.X == altin1.X && player.Y == altin1.Y && !altin1.ToplandiMi) { altin1.Topla(); skor += 10; }
                if (player.X == altin2.X && player.Y == altin2.Y && !altin2.ToplandiMi) { altin2.Topla(); skor += 10; }
                if (player.X == altin3.X && player.Y == altin3.Y && !altin3.ToplandiMi) { altin3.Topla(); skor += 10; }
            }
        }
    }
}