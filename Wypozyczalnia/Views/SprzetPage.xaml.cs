using MySql.Data.MySqlClient;

namespace Wypozyczalnia.Views;

public partial class SprzetPage : ContentPage
{
    public SprzetPage()
    {
        InitializeComponent();
        WyswietlSprzet();
    }

    private async void WyswietlSprzet()
    {
        try
        {
            using var conn = new MySqlConnection(Config.ConnectionString);
            await conn.OpenAsync();
            string sql = @"SELECT kod, sprzet.nazwa, kategorie_sprzetu.nazwa, opis, czy_wypozyczone FROM sprzet JOIN kategorie_sprzetu ON sprzet.kategoria_id = kategorie_sprzetu.id";

            var SprzetList = new List<dynamic>();

            using var cmd = new MySqlCommand(sql, conn);
            using (var reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    string kod = reader.GetString(0);
                    string nazwa = reader.GetString(1);
                    string kategoria = reader.GetString(2);
                    string opis = reader.GetString(3);
                    bool czyWypozyczone = reader.GetBoolean(4);

                    SprzetList.Add(new { kod, nazwa, kategoria, opis, czy_wypozyczone = czyWypozyczone });
                }
                SprzetCollection.ItemsSource = SprzetList;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Błąd połączenia",
                ex.Message,
                "OK");
        }
    }
}
