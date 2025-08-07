using System.Drawing;

namespace OilShop
{
    internal class PrintText
    {
        private Font font;
        private string v;

        public PrintText(string v, Font font)
        {
            this.v = v;
            this.font = font;
        }
    }
}