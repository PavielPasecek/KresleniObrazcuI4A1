using KresleniObrazcu.Tridy;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KresleniObrazcu
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window ///CHICHICHICHAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA
    {
        List<Obrazec> obrazce = new List<Obrazec>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Platno_MouseLeftButtonDown(
            object sender, MouseButtonEventArgs e)
        {
            // Zjištění souřadnic kliknutí
            Point pozice = e.GetPosition(platno);

            double x = pozice.X;
            double y = pozice.Y;

            // Výběr typu obrazce
            int typ = cmbObrazec.SelectedIndex;

            Obrazec obrazec;

            // Nastavení souřadnic

            // Nastavení tloušťky čáry
            ComboBoxItem polozkaTloustka =
                (ComboBoxItem)cmbTloustka.SelectedItem;

            double tl = double.Parse(polozkaTloustka.Content.ToString()!);
            // Nastavení barvy výplně
            int barva = cmbVypln.SelectedIndex;
            Brush barvicka;
            switch (barva)
            {
                case 0:
                    barvicka = Brushes.LightBlue;
                    break;

                case 1:
                    barvicka = Brushes.LightGreen;
                    break;

                case 2:
                    barvicka = Brushes.Yellow;
                    break;

                case 3:
                    barvicka = Brushes.LightCoral;
                    break;

                default:
                    barvicka = Brushes.Transparent;
                    break;
            }

            switch (typ)
            {
                case 0:
                    obrazec = new Obdelnik(x, y,tl ,barvicka);
                    break;

                case 1:
                    obrazec = new Elipsa(x, y,tl, barvicka);
                    break;

                case 2:
                    obrazec = new Trojuhelnik(x, y, tl, barvicka);
                    break;
                case 3:
                    obrazec = new Kruh(x, y, tl, barvicka);
                    break;

                default:
                    return;
            }
            // Vykreslení obrazce
            obrazec.NastavSirku(150,100);
            obrazec.Vykresli(platno);
            // testovaci radek
            // Uložení objektu do kolekce
            obrazce.Add(obrazec);

            // Výpis do seznamu
            lstObrazce.Items.Add(
                $"{obrazec.GetType().Name} " +
                $"X: {x:F0}, Y: {y:F0}, " +
                $"čára: {obrazec.TloustkaCary}" + 
                $"Barva: {obrazec.Vypln.ToString()}" + 
                $"Obsah: {obrazec.ZjistiObsah().ToString()}px"
                );
        }

        private void BtnSmazat_Click(
            object sender, RoutedEventArgs e)
        {
            platno.Children.Clear();
            obrazce.Clear();
            lstObrazce.Items.Clear();
        }
        private void BtnSmazat_Jeden_Click(
    object sender, RoutedEventArgs e)
        {
            int vybranyObrazec = lstObrazce.SelectedIndex;
            platno.Children.RemoveAt(vybranyObrazec);
            obrazce.RemoveAt(vybranyObrazec);
            lstObrazce.Items.RemoveAt(vybranyObrazec);


        }
    }
}