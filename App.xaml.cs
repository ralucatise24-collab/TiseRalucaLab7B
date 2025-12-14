using System;
using System.IO;
using TiseRalucaLab7.Data;

namespace TiseRalucaLab7
{
    public partial class App : Application
    {
        // Definim variabila pentru baza de date
        static ShoppingListDatabase database;

        // Proprietatea statică prin care accesăm baza de date din orice pagină
        public static ShoppingListDatabase Database
        {
            get
            {
                if (database == null)
                {
                    database = new ShoppingListDatabase(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ShoppingList.db3"));
                }
                return database;
            }
        }

        public App()
        {
            InitializeComponent();

            // ÎN .NET MAUI NU setăm MainPage aici dacă folosim CreateWindow mai jos
            // Linia cu "MainPage = ..." a fost ștearsă pentru a evita conflictele cu AppShell
        }

        // Aceasta este metoda corectă de inițializare a ferestrei în .NET MAUI
        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}