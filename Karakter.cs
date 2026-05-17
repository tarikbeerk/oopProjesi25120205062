using System;

namespace LabirentOyunu.Modeller
{
     public class Karakter : Nesne
    {
        public Karakter(int baslangicX, int baslangicY) : base(baslangicX, baslangicY, '0')
        {
        }

        public override void Ciz()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            base.Ciz();
            Console.ResetColor();
        }
       
        public void HareketEt(int deltaX, int deltaY)
        {
            X += deltaX;
            Y += deltaY;
        }
    }
}
