using ObjednavkaAI.Tridy;
using System;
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

namespace ObjednavkaAI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnVypocitat_Click(object sender, RoutedEventArgs e)
        {
            if (!decimal.TryParse(txtCena.Text, out decimal cena) || cena < 0)
            {
                MessageBox.Show("Zadejte cenu tvořenou pouze číslicemi.", "Neplatná cena", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtCena.Focus();
                return;
            }

            int doprava = cmbDoprava.SelectedIndex;

            Objednavka objednavka =
                new Objednavka(cena, doprava);

            decimal celkem = objednavka.VypocitejCelkem();

            txtVysledek.Text = $"Celkem: {celkem:N2} Kč";
        }

        private void txtCena_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !JsouPouzeCislice(e.Text);
        }

        private void txtCena_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (!e.DataObject.GetDataPresent(typeof(string)) ||
                !JsouPouzeCislice((string)e.DataObject.GetData(typeof(string))))
            {
                e.CancelCommand();
            }
        }

        private static bool JsouPouzeCislice(string text)
        {
            if (string.IsNullOrEmpty(text))
                return false;

            foreach (char znak in text)
            {
                if (!char.IsDigit(znak))
                    return false;
            }

            return true;
        }
    }
}