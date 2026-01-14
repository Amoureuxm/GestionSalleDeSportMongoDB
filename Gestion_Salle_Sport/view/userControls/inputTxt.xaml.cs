using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Gestion_Salle_Sport.view.userControls
{
    /// <summary>
    /// Logique d'interaction pour inputTxt.xaml
    /// </summary>
    public partial class inputTxt : UserControl,INotifyPropertyChanged
    {
        public inputTxt()
        {
            InitializeComponent();
            DataContext = this;
        }

        private string? placeholder;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public string? Placeholder
        {
            get { return placeholder; }
            set
            {
                if (placeholder == value) return;
                placeholder = "Saisir " + value;
                OnPropertyChanged();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            id.Clear();
            id.Focus();
        }

        private void id_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(id.Text))
            {
                tbPlaceholder.Visibility = Visibility.Visible;
            }
            else
            {
                tbPlaceholder.Visibility = Visibility.Hidden;
            }
        }

        protected bool SetProperty<T>(ref T field, T newValue, [CallerMemberName] string? propertyName = null)
        {
            if (!Equals(field, newValue))
            {
                field = newValue;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
                return true;
            }

            return false;
        }

        private string? text;

        public string? Text { get => text; set => SetProperty(ref text, value); }




        /*
        public static readonly RoutedEvent TextChangedEvent = EventManager.RegisterRoutedEvent(
        "TextChanged", RoutingStrategy.Bubble, typeof(TextChangedEventHandler), typeof(inputTxt));

            public event TextChangedEventHandler TextChanged
            {
                add { AddHandler(TextChangedEvent, value); }
                remove { RemoveHandler(TextChangedEvent, value); }
            }

            private void InternalTextBox_TextChanged(object sender, TextChangedEventArgs e)
            {
                // On lève l'événement routé
                RaiseEvent(new TextChangedEventArgs(TextChangedEvent, e.UndoAction, e.Changes));
            }
        */

    }
}
