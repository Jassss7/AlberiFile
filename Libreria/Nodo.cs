namespace Libreria
{
    public class Nodo
    {
        public long Value;
        public Nodo Left;
        public Nodo Right;

        public Nodo(long value)
        {
            Value = value;
            Left = null;
            Right = null;
        }
    }
}
