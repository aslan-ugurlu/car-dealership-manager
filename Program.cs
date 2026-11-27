using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using oto_galeri.Entity;
using oto_galeri.car;
using oto_galeri.finance;
using oto_galeri.sell;
using oto_galeri.user;

namespace oto_galeri
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın ana girdi noktası.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // First run: the database is created on first access. If it has no
            // users yet, show the registration form so an admin can be created.
            bool hasUsers;
            using (var db = new Context())
            {
                hasUsers = db.kullanicilar.Any();
            }
            if (!hasUsers)
            {
                Application.Run(new registerscreen());
            }
            Application.Run(new loginscreen());
        }
    }
}
