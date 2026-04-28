using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PieceSetConstructor
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main(string[] argv)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            string arg = string.Empty;
            foreach (string s in argv)
                if (Path.GetExtension(s).ToLower() == ".cps" && File.Exists(s))
                {
                    if (string.IsNullOrEmpty(arg))
                        arg = s;
                    else
                        Process.Start(Application.ExecutablePath, $"\"{s}\"");
                }
            Application.Run(new Form1(arg));
        }
    }
}
