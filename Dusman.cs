using LabirentOyunu.Yoneticiler;
using System;

namespace LabirentOyunu.Modeller
{
    public class Dusman : Nesne
    {
        public Dusman(int x, int y) : base(x, y, 'X')
        {}

        public override void Ciz()
        {
         Console.ForegroundColor = ConsoleColor.Red;   
         base.Ciz();
         Console.ResetColor();       
        }
        public void TakipEt(Karakter hedef, Harita yonetici)
        {
            int yeniX = X;
            int yeniY = Y;

            int farkX = hedef.X - X;
            int farkY = hedef.Y - Y;

            bool yatayGitmekIstiyorsa = Math.Abs(farkX) > Math.Abs(farkY);
            bool hareketEttiMi = false;

            if (yatayGitmekIstiyorsa)
            {
                if (farkX > 0 && yonetici.GecerliHamleMi(X + 1, Y)) { yeniX++; hareketEttiMi = true; }
                else if (farkX < 0 && yonetici.GecerliHamleMi(X - 1, Y)) { yeniX--; hareketEttiMi = true; }

                if (!hareketEttiMi)
                {
                    if (farkY > 0 && yonetici.GecerliHamleMi(X, Y + 1)) yeniY++;
                    else if (farkY < 0 && yonetici.GecerliHamleMi(X, Y - 1)) yeniY--;
                }
            }
            else
            {
                if (farkY > 0 && yonetici.GecerliHamleMi(X, Y + 1)) { yeniY++; hareketEttiMi = true; }
                else if (farkY < 0 && yonetici.GecerliHamleMi(X, Y - 1)) { yeniY--; hareketEttiMi = true; }

                if (!hareketEttiMi)
                {
                    if (farkX > 0 && yonetici.GecerliHamleMi(X + 1, Y)) yeniX++;
                    else if (farkX < 0 && yonetici.GecerliHamleMi(X - 1, Y)) yeniX--;
                }
            }

            X = yeniX;
            Y = yeniY;
        }
    }   
}
