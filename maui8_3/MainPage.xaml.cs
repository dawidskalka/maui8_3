using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace maui8_3;

public partial class MainPage : ContentPage, INotifyPropertyChanged
{
    private string _imie;
    private string _nazwisko;
    private int _wiek;
    private string _miasto;
    private string _email;

    public string Imie
    {
        get => _imie;
        set
        {
            if (_imie != value)
            {
                _imie = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PelneImie));
            }
        }
    }

    public string Nazwisko
    {
        get => _nazwisko;
        set
        {
            if (_nazwisko != value)
            {
                _nazwisko = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PelneImie));
            }
        }
    }

    public int Wiek
    {
        get => _wiek;
        set
        {
            if (_wiek != value)
            {
                _wiek = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(WiekKategoria));
            }
        }
    }

    public string Miasto
    {
        get => _miasto;
        set
        {
            if (_miasto != value)
            {
                _miasto = value;
                OnPropertyChanged();
            }
        }
    }

    public string Email
    {
        get => _email;
        set
        {
            if (_email != value)
            {
                _email = value;
                OnPropertyChanged();
            }
        }
    }

    public string PelneImie => $"{Imie} {Nazwisko}";

    public string WiekKategoria => Wiek >= 18 ? "Dorosły" : "Niepełnoletni";

    public MainPage()
    {
        InitializeComponent();

        Imie = "Jan";
        Nazwisko = "Kowalski";
        Wiek = 25;
        Miasto = "Lublin";
        Email = "jan.kowalski@example.com";

        this.BindingContext = this;
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}