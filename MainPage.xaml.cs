using MySqlConnector;
using System.Security.Cryptography;
using System.Text;

#if WINDOWS
using System.Diagnostics;
#endif

namespace Aula_w_Elektryku
{
    public partial class MainPage : ContentPage
    {
        public string[,] usernameTable = new string[100, 4];
        public List<string> users = [];
        public List<string> usernames = [];
        public int actualVersion = 2;
        Preferences prefs = new();
        bool successful = false;
        public string[] newReservations = new string[5];

        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;
            GetDataFromDatabase(true, prefs.DatabaseIP);
            userInput.ItemsSource = users;

#if WINDOWS
            WhoamiFunction();
            Autologin();
#endif
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            GetDataFromDatabase(false, prefs.DatabaseIP);
        }

        private async void btnEnter_Clicked(object sender, EventArgs e)
        {
            loading.IsVisible = true;

            if (userInput.SelectedIndex < 0)
            {
                await DisplayAlert("Błąd", "Nie wybrano użytkownika", "Zamknij");
                loading.IsVisible = false;
                return;
            }

            if (!string.IsNullOrEmpty(usernameTable[userInput.SelectedIndex, 3]))
            {
                string inputpass = null;
                bool biometricPassed = true;

                if (userInput.SelectedItem.ToString() == "[imie nazwisko admina]")
                {
                    if (DeviceInfo.Platform == DevicePlatform.Android || DeviceInfo.Platform == DevicePlatform.iOS)
                    {
                        //var request = new AuthenticationRequestConfiguration("Pokaż palec!", "Potwierdź, że jesteś sobą :D");
                        //var fingerprint = await CrossFingerprint.Current.AuthenticateAsync(request);
                        //biometricPassed = fingerprint.Authenticated;
                    }

                    if (biometricPassed)
                    {
                        await Navigation.PushAsync(new CalendarPage(userInput.SelectedItem.ToString(), Convert.ToInt16(usernameTable[userInput.SelectedIndex, 1])));
                        loading.IsVisible = false;
                        return;
                    }
                }

                if (!string.IsNullOrEmpty(passwordzik.Text))
                    inputpass = GetSHA256Hash(passwordzik.Text);

                if (inputpass == usernameTable[userInput.SelectedIndex, 3])
                {
                    await Navigation.PushAsync(new CalendarPage(userInput.SelectedItem.ToString(), Convert.ToInt16(usernameTable[userInput.SelectedIndex, 1])));
                }
                else
                {
                    await DisplayAlert("Błąd", "Niepoprawne hasło", "Zamknij");
                }
            }
            else
            {
                await Navigation.PushAsync(new CalendarPage(userInput.SelectedItem.ToString(), Convert.ToInt16(usernameTable[userInput.SelectedIndex, 1])));
            }

            loading.IsVisible = false;
        }

        private void GetDataFromDatabase(bool firstOpen, string ip)
        {
            successful = false;
            try
            {
                if (NetworkAccess.Internet != Connectivity.NetworkAccess)
                    throw new SystemException();

                string constr = $"Server={ip}; Database=aulareservations; Uid={prefs.Login}; Pwd={prefs.Password}; Port=3306;";

                if (firstOpen)
                {
                    using var connection = new MySqlConnection(constr);
                    connection.Open();
                    string stm = "SELECT * FROM users ORDER BY username;";
                    using var cmd = new MySqlCommand(stm, connection);
                    using var rd = cmd.ExecuteReader();
                    int i = 0;
                    while (rd.Read())
                    {
                        string user = rd.GetString(1);
                        users.Add(user);
                        string admin = rd.GetInt32(2).ToString();
                        string login = rd.GetString(3);
                        string pass = rd.GetValue(4).ToString();
                        usernames.Add(login);
                        usernameTable[i, 0] = user;
                        usernameTable[i, 1] = admin;
                        usernameTable[i, 2] = login;
                        usernameTable[i, 3] = pass;
                        i++;
                    }
                }
                else
                {
                    using var connection = new MySqlConnection(constr);
                    connection.Open();
                    using var cmd1 = new MySqlCommand("SELECT * FROM updates", connection);
                    using var rdUpdate = cmd1.ExecuteReader();
                    while (rdUpdate.Read())
                    {
                        string releasedate = rdUpdate.GetString(0);
                        int version = rdUpdate.GetInt32(1);
                        if (version > actualVersion)
                            DisplayAlert("Aktualizacja", $"Od {releasedate} jest dostępna nowa aktualizacja!", "Ok");
                    }

                    connection.Close();
                    connection.Open();
                    using var cmd2 = new MySqlCommand("SELECT * FROM notifications", connection);
                    using var rdNotify = cmd2.ExecuteReader();
                    while (rdNotify.Read())
                    {
                        if (!string.IsNullOrEmpty(rdNotify.GetString(0)))
                        {
                            newReservations[0] = rdNotify.GetString(0);
                            newReservations[1] = rdNotify.GetString(1);
                            newReservations[2] = rdNotify.GetString(2);
                            newReservations[3] = rdNotify.GetString(3);
                            newReservations[4] = "t";
                        }
                        else
                        {
                            newReservations[4] = "n";
                        }
                    }

                    connection.Close();/*
                    connection.Open();
                    using var cmd3 = new MySqlCommand("DELETE FROM notifications", connection);
                    cmd3.ExecuteNonQuery();*/
                }

                successful = true;
            }
            catch (SystemException)
            {
                DisplayAlert("Brak Internetu", "Połącz się z Internetem, aby kontynuować.", "OK");
            }
            catch
            {
                GetDataFromDatabase(firstOpen, prefs.DatabaseIPAlter);
                if (!successful)
                    DisplayAlert("Błąd", "Nie udało się połączyć z bazą danych.", "OK");
            }
        }

        private void Powiadomienie()
        {

            //await Toast.Make("Nowa rezerwacja dodana!").Show();
        }

#if WINDOWS
        private void WhoamiFunction()
        {
            try
            {
                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        WindowStyle = ProcessWindowStyle.Hidden,
                        FileName = "cmd.exe",
                        Arguments = "/c echo %username%",
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        CreateNoWindow = true
                    }
                };
                process.Start();
                string output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();
                userlogin.Text = output.Trim();
            }
            catch
            {
                userlogin.Text = "Unknown";
            }
        }

        private void Autologin()
        {
            if (usernames.Contains(userlogin.Text))
            {
                int autouserindex = usernames.IndexOf(userlogin.Text);
                string autologinuser = users[autouserindex];
                Navigation.PushAsync(new CalendarPage(autologinuser, Convert.ToInt32(usernameTable[autouserindex, 1])));
            }
        }
#endif

        static string GetSHA256Hash(string input)
        {
            using SHA256 sha256 = SHA256.Create();
            byte[] inputBytes = Encoding.UTF8.GetBytes(input);
            byte[] hashBytes = sha256.ComputeHash(inputBytes);
            StringBuilder builder = new();
            foreach (var t in hashBytes)
                builder.Append(t.ToString("x2"));
            return builder.ToString();
        }

        private void userInput_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (userInput.SelectedIndex < 0) return;

            passwordzik.IsVisible = !string.IsNullOrEmpty(usernameTable[userInput.SelectedIndex, 3]);
            if(userInput.SelectedItem.ToString() == "[imie nazwisko admina]" && string.IsNullOrEmpty(passwordzik.Text))
            {
                btnEnter.IsEnabled = false;
            }
            else
            {
                btnEnter.IsEnabled = true;
            }
        }

        private void passwordzik_TextChanged(object sender, TextChangedEventArgs e)
        {
            btnEnter.IsEnabled = !string.IsNullOrEmpty(passwordzik.Text);
        }

        private void restartBaseBtn_Clicked(object sender, EventArgs e)
        {
            Navigation.PushAsync(new MainPage());
            Navigation.RemovePage(this);
        }
    }
}
