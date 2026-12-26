using Aula_w_Elektryku.ViewModels;
using System.Collections.ObjectModel;
using MySqlConnector;

namespace Aula_w_Elektryku
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class DayPage : ContentPage
	{
        public string Username;

        public ObservableCollection<DayPageView> Lessions { get; set; }

        Preferences prefs = new Preferences();
        public DateTime ReservationDay { get; set; }
        public int Admin { get; set; }
        public DayPage (DateTime senderDay, string username, int admin)
		{
			InitializeComponent();
			ReservationDay = senderDay;
            Username = username;
            Admin = admin;
            GetDataFromDatabase();
            resDay.Text = ReservationDay.ToLongDateString();
            BindingContext = this;
		}

        private void dayView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.Count != 0)
                if (e.CurrentSelection[0] is DayPageView txt && txt.LessionNumber != 0)
                {
                    int lession = txt.LessionNumber;
                    Navigation.PushAsync(new ReservationEdit(lession, ReservationDay, Username, Admin, new string[] {"n","",""}));
                    dayView.SelectedItem = null;
                }
        }
        private void GetDataFromDatabase()
        {
            Lessions = new ObservableCollection<DayPageView>();
            try
            {
                if (NetworkAccess.Internet != Connectivity.NetworkAccess)
                    throw new SystemException();
                MySqlConnection connection;
                string constr = $"Server={prefs.DatabaseIP}; Database=aulareservations; Uid={prefs.Login}; Pwd={prefs.Password}; Port=3306;";
                connection = new MySqlConnection(constr);
                connection.Open();
                var stm = $"SELECT * FROM daypageview WHERE ReservationDate='{ReservationDay:yyyy-MM-dd}'";
                var cmd = new MySqlCommand(stm, connection);
                MySqlDataReader rd = cmd.ExecuteReader();
                int i = 1;
                while (rd.Read())
                {
                    int lek = rd.GetInt32(0);
                    if (i==lek)
                    {
                        Lessions.Add(new DayPageView
                        {
                            LessionNumber = lek,
                            IsReserved = rd.GetString(1),
                            ReservationName = rd.GetString(2),
                            LessionTime = rd.GetString(3),
                            EarlierEndLabelTime = rd.GetValue(12).ToString(),
                        });
                    }
                    else
                    {
                        Lessions.Add(new DayPageView
                        {
                            LessionNumber = i,
                            IsReserved = "Zajęte przez ",
                            ReservationName = "Jan Testowy",
                            LessionTime = "8:00 - 8:45",
                            EarlierEndLabelTime = "",
                        });
                    }
                    i++;
                }
                connection.Close();
            }
            catch (Exception ex)
            {
                DisplayAlert("Straciłem kontakt z bazą! (◡︵◡)", $"Nie jestem funkcjonalną aplikcją bez Internetu, Houston. Przywróć połączenie ze światem, aby działać dalej :) {ex.ToString()}", "Rozumiem, już działam");
                for (byte i = 1; i < 10; i++)
                {
                    Lessions.Add(new DayPageView
                    {
                        LessionNumber = i,
                        IsReserved = "Zajęte przez ",
                        ReservationName = "Jan Testowy",
                        LessionTime = "8:00 - 8:45",
                        EarlierEndLabelTime = "",
                    });
                }
            }
            if(Lessions.Count == 0)
            {
                if(Admin == 1)
                    addLessions.IsVisible = true; 
                else addLessions.IsVisible = false;
                multi.IsVisible = false;
            }
            else
            {
                addLessions.IsVisible = false;
                multi.IsVisible = true;
            }
        }

        private async void multi_Clicked(object sender, EventArgs e)
        {
            string[] listalekcji = {"1","2","3","4","5","6","7","8","9","10"};
            string startlession = await DisplayActionSheet("Wybierz lekcję początkową", "Anuluj", null,listalekcji);
            string endlession = await DisplayActionSheet("Wybierz lekcję końcową", "Anuluj", null,listalekcji);
            if(startlession==null || endlession==null || startlession == "Anuluj" || endlession == "Anuluj") { return; }
            if(Convert.ToInt32(startlession)< Convert.ToInt32(endlession))
                if(listalekcji.Contains(startlession) && listalekcji.Contains(endlession))
                    Navigation.PushAsync(new ReservationEdit(Convert.ToInt32(startlession), ReservationDay, Username, Admin, new string[] { "t", startlession, endlession }));
        }
        
        private void addLessions_Clicked(object sender, EventArgs e)
        {
            DatabaseOperation($"INSERT Into daypageview (LessionNumber,IsReserved,ReservationName,LessionTime,ReservationDate,earlierTime) VALUES" +
                $"(1,\"Wolne\",\"\",\"8:00 - 8:45\",\"{ReservationDay:yyyy-MM-dd}\",\"\")," +
                $"(2,\"Wolne\",\"\",\"8:50 - 9:35\",\"{ReservationDay:yyyy-MM-dd}\",\"\")," +
                $"(3,\"Wolne\",\"\",\"9:40 - 10:25\",\"{ReservationDay:yyyy-MM-dd}\",\"\")," +
                $"(4,\"Wolne\",\"\",\"10:40 - 11:25\",\"{ReservationDay:yyyy-MM-dd}\",\"\")," +
                $"(5,\"Wolne\",\"\",\"11:35 - 12:20\",\"{ReservationDay:yyyy-MM-dd}\",\"\")," +
                $"(6,\"Wolne\",\"\",\"12:30 - 13:15\",\"{ReservationDay:yyyy-MM-dd}\",\"\")," +
                $"(7,\"Wolne\",\"\",\"13:20 - 14:05\",\"{ReservationDay:yyyy-MM-dd}\",\"\")," +
                $"(8,\"Wolne\",\"\",\"14:10 - 14:55\",\"{ReservationDay:yyyy-MM-dd}\",\"\")," +
                $"(9,\"Wolne\",\"\",\"15:00 - 15:45\",\"{ReservationDay:yyyy-MM-dd}\",\"\")," +
                $"(10,\"Wolne\",\"\",\"16:00 - 20:00\",\"{ReservationDay:yyyy-MM-dd}\",\"\");");
            DisplayAlert("Aktualizacja", "Dodano lekcje do tego dnia.", "Ok");
            Navigation.PopAsync();
        }
        private void DatabaseOperation(string query)
        {
            try
            {
                if (NetworkAccess.Internet != Connectivity.NetworkAccess)
                    throw new SystemException();
                MySqlConnection connection;
                string constr = $"Server= {prefs.DatabaseIP} ; Database=aulareservations; Uid={prefs.Login}; Pwd= {prefs.Password}; Port=3306;";
                connection = new MySqlConnection(constr);
                connection.Open();
                var cmd = new MySqlCommand(query, connection);
                cmd.ExecuteNonQuery();
                connection.Close();
            }
            catch (Exception ex)
            {
                DisplayAlert("Straciłem kontakt z bazą! (◡︵◡)", $"Nie jestem funkcjonalną aplikcją bez Internetu, Houston. Przywróć połączenie ze światem, aby działać dalej :) {ex.ToString()}", "Rozumiem, już działam");
            }
        }
    }
}