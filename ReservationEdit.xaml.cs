using Aula_w_Elektryku.ViewModels;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Networking;
using Microsoft.Maui.Storage;

namespace Aula_w_Elektryku
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ReservationEdit : ContentPage
    {
        public ObservableCollection<ReservationEditView> Reservations { get; set; }
        public List<string> Tematy { get; set; } = new List<string> { "", "Sprawdzian", "Próba do wydarzenia", "Lekcja", "Wydarzenie", "Konkurs", "Wynajem", "Inne" };

        public DateTime dataRezer;
        public string Username;
        public string[] Multi;
        public int nrLek;
        Preferences prefs = new();
        public int Admin { get; set; }
        public bool fasterEdited = false;

        public ReservationEdit(int nrlekcji, DateTime data, string username, int admin, string[] multi)
        {
            InitializeComponent();

            dataRezer = data;
            Username = username;
            Multi = multi;
            Admin = admin;
            nrLek = nrlekcji;
            microCount.SelectedIndex = 0;

            Reservations = [new ReservationEditView()];

            foreach (string item in Tematy)
                temat.Items.Add(item);

            if (Multi[0] == "n")
                resDay.Text = $"Lekcja nr {nrlekcji}";
            else if (Multi[0] == "t")
                resDay.Text = $"Lekcje nr {Multi[1]} - {Multi[2]}";
            
            SyncingReservation();
            BindingContext = this;
        }

        private async void saveBtn_Clicked(object sender, EventArgs e)
        {
            loading.IsVisible = true;

            try
            {
                string constr = $"Server={prefs.DatabaseIP}; Database=aulareservations; Uid={prefs.Login}; Pwd={prefs.Password}; Port=3306;";
                using var connection = new MySqlConnection(constr);
                connection.Open();

                string stm = Multi[0] == "n"
                    ? $"SELECT * FROM daypageview WHERE ReservationDate='{dataRezer:yyyy-MM-dd}' and LessionNumber={nrLek}"
                    : $"SELECT * FROM daypageview WHERE ReservationDate='{dataRezer:yyyy-MM-dd}' LIMIT {Convert.ToInt32(Multi[1]) - 1},{Convert.ToInt32(Multi[2]) - Convert.ToInt32(Multi[1]) + 1}";

                using var cmd = new MySqlCommand(stm, connection);
                using var rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    if (!Username.Equals(rd.GetString(2)) && rd.GetString(2) != "" && !Username.Equals("[imie nazwisko admina]") && Admin != 1)
                    {
                        fasterEdited = true;
                        break;
                    }
                }
            }
            catch
            {
                await DisplayAlert("Straciłem kontakt z bazą!", "Brak połączenia z Internetem. Przywróć połączenie, aby kontynuować.", "Rozumiem");
                return;
            }

            if (!fasterEdited)
            {
                int islamps = isLights.IsChecked ? 1 : 0;
                int iscomputer = isComputer.IsChecked ? 1 : 0;
                int ismicro = isMicro.IsChecked ? 1 : 0;
                int ismusic = isMusic.IsChecked ? 1 : 0;

                if (ismicro == 1 && microCount.SelectedIndex == 0)
                {
                    await DisplayAlert("Błąd", "Wybierz ilość mikrofonów", "OK");
                    return;
                }

                var micCount = microCount.SelectedItem?.ToString() ?? "0";
                var topic = temat.SelectedItem?.ToString() ?? "";
                var details = reservationDetails.Text ?? "";
                var early = isEarlyReservationEnd.IsChecked ? earlyTime.Time.ToString() : "";
                string cmd;

                if (Multi[0] == "n")
                {
                    cmd = $"UPDATE daypageview SET isLamps={islamps}, isLaptop={iscomputer}, isMicro={ismicro}, isMusic={ismusic}, microCount={micCount}, Topic=\"{topic}\", Details=\"{details}\", IsReserved=\"Zajęte przez \", ReservationName=\"{Username}\", earlierTime=\"{early}\" WHERE ReservationDate=\"{dataRezer:yyyy-MM-dd}\" and LessionNumber={nrLek};";
                    DatabaseOperation(cmd);
                }
                else
                {
                    for (int i = Convert.ToInt32(Multi[1]); i <= Convert.ToInt32(Multi[2]); i++)
                    {
                        cmd = $"UPDATE daypageview SET isLamps={islamps}, isLaptop={iscomputer}, isMicro={ismicro}, isMusic={ismusic}, microCount={micCount}, Topic=\"{topic}\", Details=\"{details}\", IsReserved=\"Zajęte przez \", ReservationName=\"{Username}\", earlierTime=\"{early}\" WHERE ReservationDate=\"{dataRezer:yyyy-MM-dd}\" and LessionNumber={i};";
                        DatabaseOperation(cmd);
                    }
                }
                if (Multi[0]=="n")
                    DatabaseOperation($"INSERT INTO notifications(NotifyText, lekcja, user, day) VALUES(\"Utworzono rezerwację dla {Username} w dniu {dataRezer:yyyy-MM-dd} na {nrLek} lekcji\",\"{nrLek}\",\"{Username}\",\"{dataRezer:yyyy-MM-dd}\");");
                else 
                    DatabaseOperation($"INSERT INTO notifications(NotifyText, lekcja, user, day) VALUES(\"Utworzono rezerwację dla {Username} w dniu {dataRezer:yyyy-MM-dd} na {Multi[1]} - {Multi[2]} lekcji\",\"{nrLek}\",\"{Username}\",\"{dataRezer:yyyy-MM-dd}\");");

                await DisplayAlert("OK", "Zapisano!", "OK");
            }
            else
            {
                await DisplayAlert("Błąd", "Ktoś zdążył już zarezerwować tę lekcję.", "OK");
            }

            await Navigation.PopAsync();
        }

        private async void deleteBtn_Clicked(object sender, EventArgs e)
        {
            loading.IsVisible = true;

            string cmd = $"UPDATE daypageview SET isLamps=0, isLaptop=0, isMicro=0, isMusic=0, microCount=0, Topic=\"\", Details=\"\", IsReserved=\"Wolne\", ReservationName=\"\", earlierTime=\"\" WHERE ReservationDate=\"{dataRezer:yyyy-MM-dd}\" and LessionNumber={nrLek};";
            DatabaseOperation(cmd);

            await DisplayAlert("OK", "Anulowano rezerwację!", "OK");
            await Navigation.PopAsync();
        }

        private void SyncingReservation()
        {
            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                    throw new SystemException();

                string constr = $"Server={prefs.DatabaseIP}; Database=aulareservations; Uid={prefs.Login}; Pwd={prefs.Password}; Port=3306;";
                using var connection = new MySqlConnection(constr);
                connection.Open();

                string stm = $"SELECT * FROM daypageview WHERE ReservationDate='{dataRezer:yyyy-MM-dd}' and LessionNumber={nrLek}";
                using var cmd = new MySqlCommand(stm, connection);
                using var rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    bool isuser = Username == rd.GetString(2) || string.IsNullOrEmpty(rd.GetString(2)) || Username == "[imie nazwisko admina]" || Admin == 1;

                    if (isuser && dataRezer.Date >= DateTime.Now.Date)
                    {
                        saveBtn.IsEnabled = true;
                        deleteBtn.IsEnabled = true;
                        temat.IsEnabled = true;
                        reservationDetails.IsEnabled = true;
                        isComputer.IsEnabled = true;
                        isLights.IsEnabled = true;
                        isMusic.IsEnabled = true;
                        isMicro.IsEnabled = true;
                        microCount.IsEnabled = true;
                        earlyTime.IsEnabled = true;
                        isEarlyReservationEnd.IsEnabled = true;
                        status.Text = "";
                    }
                    else
                    {
                        saveBtn.IsEnabled = false;
                        deleteBtn.IsEnabled = false;
                        temat.IsEnabled = false;
                        reservationDetails.IsEnabled = false;
                        isComputer.IsEnabled = false;
                        isLights.IsEnabled = false;
                        isMusic.IsEnabled = false;
                        isMicro.IsEnabled = false;
                        microCount.IsEnabled = false;
                        earlyTime.IsEnabled = false;
                        isEarlyReservationEnd.IsEnabled = false;
                        status.Text = "Tryb podglądu, edycja niemożliwa.";
                    }

                    temat.SelectedItem = rd.GetString(5);
                    reservationDetails.Text = rd.GetString(6);
                    isComputer.IsChecked = rd.GetInt16(7) != 0;
                    isLights.IsChecked = rd.GetInt16(8) != 0;
                    isMicro.IsChecked = rd.GetInt16(9) != 0;
                    microCount.SelectedIndex = rd.GetInt16(10);
                    isMusic.IsChecked = rd.GetInt16(11) != 0;
                    isEarlyReservationEnd.IsChecked = rd.GetValue(12).ToString() != null && rd.GetValue(12).ToString() != "";
                    if (isEarlyReservationEnd.IsChecked)
                    {
                        earlyTime.Time = TimeSpan.Parse(rd.GetValue(12).ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                DisplayAlert("Straciłem kontakt z bazą!", $"Brak połączenia z Internetem. Przywróć połączenie, aby kontynuować. {ex.ToString()}", "Rozumiem");
            }
        }

        private void DatabaseOperation(string query)
        {
            try
            {
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                    throw new SystemException();

                string constr = $"Server={prefs.DatabaseIP}; Database=aulareservations; Uid={prefs.Login}; Pwd={prefs.Password}; Port=3306;";
                using var connection = new MySqlConnection(constr);
                connection.Open();

                using var cmd = new MySqlCommand(query, connection);
                cmd.ExecuteNonQuery();
            }
            catch
            {
                DisplayAlert("Straciłem kontakt z bazą!", "Brak połączenia z Internetem. Przywróć połączenie, aby kontynuować.", "Rozumiem");
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            
        }

        private void reservationDetails_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(reservationDetails.Text) && temat.SelectedIndex > 3)
                saveBtn.IsEnabled = false;
            else
                saveBtn.IsEnabled = true;
        }

        private void temat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (temat.SelectedItem != null && (temat.SelectedIndex < 4 && temat.SelectedIndex > 0))
                saveBtn.IsEnabled = true;
            else
                saveBtn.IsEnabled = !string.IsNullOrEmpty(reservationDetails.Text);
        }

        private void ContentPage_SizeChanged(object sender, EventArgs e)
        {
            // Dostosowanie do rozdzielczości – pozostawione puste
            if (this.Window.Width < 1000)
            {
                grid0.SetColumn(gridLayout, 0);
                grid0.SetColumnSpan(gridLayout, 3);
                gridMain.SetRow(microCount, 4);
                gridMain.SetColumn(microCount, 0);
                gridMain.SetColumnSpan(microCount, 2);
                gridMain.SetRow(isEarlyReservationEnd, 5);
                gridMain.SetColumn(isEarlyReservationEnd, 0);
                gridMain.SetRow(lbEarlyEnd, 5);
                gridMain.SetColumn(lbEarlyEnd, 1);
                gridMain.SetRow(earlyTime, 6);
                gridMain.SetColumn(earlyTime, 0);
                gridMain.SetColumnSpan(earlyTime, 2);
            }
            else
            {
                grid0.SetColumn(gridLayout, 1);
                grid0.SetColumnSpan(gridLayout, 1);
                gridMain.SetRow(microCount, 3);
                gridMain.SetColumn(microCount, 2);
                gridMain.SetColumnSpan(microCount, 0);
                gridMain.SetRow(isEarlyReservationEnd, 4);
                gridMain.SetColumn(isEarlyReservationEnd, 0);
                gridMain.SetRow(lbEarlyEnd, 4);
                gridMain.SetColumn(lbEarlyEnd, 1);
                gridMain.SetRow(earlyTime, 4);
                gridMain.SetColumn(earlyTime, 2);
                gridMain.SetColumnSpan(earlyTime, 0);
            }
        }
    }
}
