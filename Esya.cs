using LabirentOyunu;
using System;

namespace oopprojesi
{
    public class Esya : Nesne
    {
        public bool ToplandiMi { get; private set; }

        public Esya(int x, int y) : base(x, y, '$')
        {
            ToplandiMi = false;
        }

        public override void Ciz()
        {
            if (!ToplandiMi)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                base.Ciz();
                Console.ResetColor();
            }
        }

        public void Topla()
        {
            ToplandiMi = true;
        }
    }
}
