using System;
using System.IO;

namespace oopprojesi
{
    public class SkorYoneticisi
    {
        private string dosyaYolu = "skorlar.txt";

        public void SkorKaydet(int skor)
        {
            try
            {
                using (StreamWriter sw = File.AppendText(dosyaYolu))
                {
                    sw.WriteLine("Tarih: " + DateTime.Now.ToString("g") + " | Kazanılan Skor: " + skor);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Skor Kaydedilirken Sistemsel Bir Hata Oluştu: " + ex.Message);
            }
        }

        public void SkorlariOku()
        {
            try
            {
                if (File.Exists(dosyaYolu))
                {
                    Console.WriteLine("\n--- GEÇMİŞ OYUN SKORLARI ---");
                    string[] satirlar = File.ReadAllLines(dosyaYolu);
                    foreach (string satir in satirlar)
                    {
                        Console.WriteLine(satir);
                    }
                }
                else
                {
                    Console.WriteLine("\nHenüz Kaydedilmiş Bir Skor Bulunmuyor.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Skorlar Okunurken Bir Hata Oluştu: " + ex.Message);
            }
        }

        public void SonSkoruGuncelle(int yeniSkor)
        {
            try
            {
                if (File.Exists(dosyaYolu))
                {
                    string[] satirlar = File.ReadAllLines(dosyaYolu);
                    if (satirlar.Length > 0)
                    {
                        satirlar[satirlar.Length - 1] = "Tarih: " + DateTime.Now.ToString("g") + " | (GÜNCELLENDİ) Yeni Skor: " + yeniSkor;
                        File.WriteAllLines(dosyaYolu, satirlar); 
                        Console.WriteLine("\n[Sistem] Son skor başarıyla güncellendi (UPDATE yapıldı).");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Skor güncellenirken hata oluştu: " + ex.Message);
            }
        }

        public void SkorlariSil()
        {
            try
            {
                if (File.Exists(dosyaYolu))
                {
                    File.Delete(dosyaYolu); 
                    Console.WriteLine("\n[Sistem] Tüm skor geçmişi başarıyla silindi (DELETE yapıldı).");
                }
                else
                {
                    Console.WriteLine("\n[Sistem] Silinecek bir skor geçmişi zaten yok.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Skorlar silinirken hata oluştu: " + ex.Message);
            }
        }
    }
}