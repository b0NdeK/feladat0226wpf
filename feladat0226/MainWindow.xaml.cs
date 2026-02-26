using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace feladat260226
{
    public partial class MainWindow : Window
    {
        List<string> szelvenySorok = new List<string>();
        List<int> huzottSzamok = new List<int>();

        public MainWindow()
        {
            InitializeComponent();
            icRacs.ItemsSource = Enumerable.Range(1, 80).ToList();
        }

        private void btnBetoltes_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == false) return;

            szelvenySorok = File.ReadAllLines(ofd.FileName)
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToList();

            lbSzelvenyek.ItemsSource = szelvenySorok;

            txtTet.Text = "";
            txtSzorzo.Text = "";
            txtNyeremeny.Text = "";
        }

        private void btnSorsolas_Click(object sender, RoutedEventArgs e)
        {
            Random rnd = new Random();

            huzottSzamok = Enumerable.Range(1, 80)
                .OrderBy(x => rnd.Next())
                .Take(20)
                .OrderBy(x => x)
                .ToList();

            txtHuzas.Text = String.Join(", ", huzottSzamok);

            if (lbSzelvenyek.SelectedIndex != -1)
                lbValtas(null, null);
        }

        private void lbValtas(object sender, SelectionChangedEventArgs e)
        {
            if (lbSzelvenyek.SelectedIndex == -1) return;

            string sor = lbSzelvenyek.Items[lbSzelvenyek.SelectedIndex].ToString();

            int tet = TetKiszed(sor);
            List<int> tippek = TippekKiszed(sor);

            int szorzo = Szorzo(huzottSzamok, tippek);
            int nyeremeny = tet * szorzo;

            txtTet.Text = "Tét: " + tet;
            txtSzorzo.Text = "Szorzó: " + szorzo;
            txtNyeremeny.Text = "Nyeremény: " + nyeremeny;
        }

        private int TetKiszed(string sor)
        {
            if (!sor.Contains('!')) return 1;

            string fej = sor.Split('!')[0];
            string[] fejMezok = fej.Split(',');

            if (fejMezok.Length < 2) return 1;

            int tet;
            if (int.TryParse(fejMezok[1].Trim(), out tet))
                return tet;

            return 1;
        }

        private List<int> TippekKiszed(string sor)
        {
            if (sor.Contains('!'))
            {
                string jobb = sor.Split('!')[1];

                return jobb.Split(',')
                           .Select(x => x.Trim())
                           .Where(x => int.TryParse(x, out _))
                           .Select(int.Parse)
                           .ToList();
            }

            return sor.Split(new[] { ';', ',', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                      .Select(x => x.Trim())
                      .Where(x => int.TryParse(x, out _))
                      .Select(int.Parse)
                      .ToList();
        }

        private int Szorzo(List<int> kenoSzamai, List<int> tippek)
        {
            Dictionary<String, int> nyeroParok = new Dictionary<string, int>(){
                {"10-10",1000000}, {"10-9",8000}, {"10-8",350}, {"10-7",30}, {"10-6",3}, {"10-5",1}, {"10-0",2},
                {"9-9",100000}, {"9-8",1200}, {"9-7",100}, {"9-6",12}, {"9-5",3}, {"9-0",1},
                {"8-8",20000}, {"8-7",350}, {"8-6",25}, {"8-5",5}, {"8-0",1},
                {"7-7",5000}, {"7-6",60}, {"7-5",6}, {"7-4",1}, {"7-0",1},
                {"6-6",500}, {"6-5",20}, {"6-4",3}, {"6-0",1},
                {"5-5",200}, {"5-4",10}, {"5-3",2},
                {"4-4",100}, {"4-3",2},
                {"3-3",15}, {"3-2",1},
                {"2-2",6},
                {"1-1",2}
            };

            if (kenoSzamai == null) return 0;
            if (kenoSzamai.Count == 0) return 0;

            int jatekTipus = tippek.Count;

            int talalatokSzama = 0;
            foreach (int tipp in tippek)
            {
                if (kenoSzamai.Contains(tipp))
                    talalatokSzama++;
            }

            string kulcs = jatekTipus + "-" + talalatokSzama;

            if (nyeroParok.Keys.Contains(kulcs))
                return nyeroParok[kulcs];
            else
                return 0;
        }
    }
}