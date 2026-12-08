using System;
using System.Collections.Generic;
using System.Text;

namespace MovieDesktop
{
    public class Program
    {
        [STAThread]

        public static void Main(string[] args)
        {
            if(args.Length > 0 && args[0] == "--stat")
            {
                Statisztika.Run();
            }
            else
            {
                var app = new App();
                app.InitializeComponent();
                app.Run();
            }
        }
    }
}
