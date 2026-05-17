using System;

namespace LabirentOyunu
{
    public abstract class Nesne
    {

    public int X { get; set; }
    public int Y { get; set; }
    public char Sembol { get; set; }
    
        public Nesne(int x, int y, char sembol)
        {
            X = x;
            Y = y;
            Sembol = sembol;
        }
        public virtual void Ciz()
        {
            
            Console.SetCursorPosition(X, Y);
            Console.Write(Sembol);
        }
    }
}