using Aula_w_Elektryku.Models;
using System;
using System.Collections.Generic;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace Aula_w_Elektryku
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SettingsPage : ContentPage
    {
        //public List<string> Motywy { get; set; } = new List<string> { "Mango", "Summer sea", "Coral", "Candy shop", "Dark", "Autumn" };
        public List<string> Usersi { get; set; }
        public string[,] Themes { get; set; } = new string[15,25];
        public string CurrentUser { get; set; }
        public int Admin { get; set; }
        public SettingsPage(string loggeduser, int isAdmin)
        {
            InitializeComponent();
            GetListDatabase("SELECT * FROM users ORDER BY username;");
            CurrentUser = loggeduser;
            Admin = isAdmin;
            if(Admin == 1)
            {
                newUserlb.IsVisible = true;
                //newUserGrid.IsVisible = true;
                deleteUserlb.IsVisible = true;
                //gridSql.IsVisible = true;
                //deleteUserGrid.IsVisible = true;
                deleteUserBtn.IsEnabled = true;
                addNewUserBtn.IsEnabled = true;
                sqlEntry.IsEnabled = true;
                executeSQL.IsEnabled = true;
            }
            else
            {
                newUserlb.IsVisible = false;
                //newUserGrid.IsVisible = false;
                deleteUserlb.IsVisible = false;
                //deleteUserGrid.IsVisible = false;
                //gridSql.IsVisible = false;
                deleteUserBtn.IsEnabled = false;
                addNewUserBtn.IsEnabled = false;
                sqlEntry.IsEnabled = false;
                executeSQL.IsEnabled = false;
            }
            if(Admin == 0)
            {
                nauPicker.IsEnabled = false;
            }
            else { nauPicker.IsEnabled = true;}

            GetTableDatabase("SELECT * FROM themes ORDER BY name;");

            for (int i = 0; i < 15; i++)
                if(Themes[i, 0]!=null)
                    motywPicker.Items.Add(Themes[i, 0]);
            foreach (string item in Usersi)
            {
                deleteUser.Items.Add(item);
                nauPicker.Items.Add(item);
            }
        }

        private void motywPicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            Application.Current.Resources["PrimaryBackground"] = Themes[motywPicker.SelectedIndex,1];
            App.Current.Resources["SecondaryBackground"] = Themes[motywPicker.SelectedIndex, 2];
            App.Current.Resources["CheckboxColor"] = Themes[motywPicker.SelectedIndex, 3];
            App.Current.Resources["TransparentBackground"] = Themes[motywPicker.SelectedIndex, 4];
            App.Current.Resources["FontColor"] = Themes[motywPicker.SelectedIndex, 5];
            App.Current.Resources["SecondaryFontColor"] = Themes[motywPicker.SelectedIndex, 6];
            App.Current.Resources["CTAFontColor"] = Themes[motywPicker.SelectedIndex, 7];
            App.Current.Resources["AdminBtnFontColor"] = Themes[motywPicker.SelectedIndex, 8];
            App.Current.Resources["ProgressBarColor"] = Themes[motywPicker.SelectedIndex, 9];
            /*
            App.Current.Resources["FontColor"] = Color.Black;
            switch (motywPicker.SelectedIndex)
            {
                case 0:
                    App.Current.Resources["PrimaryBackground"] = Color.Orange;
                    App.Current.Resources["SecondaryBackground"] = Color.Green;
                    App.Current.Resources["FontColor"] = Color.Black;
                    break;
                case 1:
                    App.Current.Resources["PrimaryBackground"] = Color.LightBlue;
                    App.Current.Resources["SecondaryBackground"] = Color.LightGreen;
                    break;
                case 2:
                    App.Current.Resources["PrimaryBackground"] = Color.LightCoral;
                    App.Current.Resources["SecondaryBackground"] = Color.LightBlue;
                    break;
                case 3:
                    App.Current.Resources["PrimaryBackground"] = Color.Violet;
                    App.Current.Resources["SecondaryBackground"] = Color.Pink;
                    break;
                case 4:
                    App.Current.Resources["PrimaryBackground"] = Color.Black;
                    App.Current.Resources["SecondaryBackground"] = Color.FromHex("#3b3b3b");
                    App.Current.Resources["FontColor"] = Color.WhiteSmoke;
                    break;
                case 5:
                    App.Current.Resources["PrimaryBackground"] = Color.FromHex("#f85f00");
                    App.Current.Resources["SecondaryBackground"] = Color.FromHex("#901010");
                    App.Current.Resources["FontColor"] = Color.Black;
                    break;
                default:
                    break;
            }*/
        }

        private void addNewUserBtn_Clicked(object sender, EventArgs e)
        {
            try
            {
                ExecuteNonQuery($"INSERT INTO users(username,admin,login,pass) VALUES(\"{newUser.Text}\",0,\"{newUserLogin.Text}\",\"{newUserPass.Text}\");");
                DisplayAlert("Operacja na userach", $"Użytkownik {newUser.Text} został dodany pomyślnie.","Ok");
                newUser.Text = "";
            }
            catch
            {
                DisplayAlert("Operacja na userach", $"Operacja dodawania użytkownika zakończona niepowodzeniem.", "Ok");
            }
        }

        private void deleteUserBtn_Clicked(object sender, EventArgs e)
        {
            try
            {
                ExecuteNonQuery($"DELETE FROM users WHERE username=\"{deleteUser.SelectedItem}\";");
                DisplayAlert("Operacja na userach", $"Użytkownik {newUser.Text} został usunięty pomyślnie.", "Ok");
            }
            catch
            {
                DisplayAlert("Operacja na userach", $"Operacja usuwania użytkownika zakończona niepowodzeniem.", "Ok");
            }
        }
        private void ExecuteNonQuery(string query)
        {
            DB dB = new DB();
            dB.DatabaseOperation(query);
            if (!string.IsNullOrWhiteSpace(dB.errorDialog))
                DisplayAlert(dB.errorTitle, dB.errorDialog, dB.errorOkButton);
        }

        private void GetListDatabase(string query)
        {
            DB dB = new DB();
            Usersi = dB.DatabaseOperationList(query);
        }
        private void GetTableDatabase(string query)
        {
            DB dB = new DB();
            Themes = dB.DatabaseOperation2DTable(query);
        }

        private void reservationsAdd_Clicked(object sender, EventArgs e)
        {
            DateTime rozp = startDate.Date;
            DateTime koniec = endDate.Date;
            string rezUser = CurrentUser;
            if (Admin != 0)
            {
                rezUser = (string)nauPicker.SelectedItem;
            }
            if(lession.SelectedIndex==-1 || topicPicker.SelectedIndex == -1)
            {
                DisplayAlert("Zmiana rezerwacji", "Wybierz numer lekcji i temat, aby zrealizować rezerwację!", "OK");
            }
            else
            {
                while (rozp <= koniec)
                {
                    string cmd = $"UPDATE daypageview " +
                        $"SET isLamps=false," +
                        $"isLaptop=false," +
                        $"isMicro=false," +
                        $"isMusic=false," +
                        $"microCount=0," +
                        $"Topic=\"{topicPicker.SelectedItem}\"," +
                        $"Details=\"\"," +
                        $"IsReserved=\"Zajęte przez \"," +
                        $"ReservationName=\"{rezUser}\" " +
                        $"WHERE ReservationDate=\"{rozp:yyyy-MM-dd}\" and LessionNumber={lession.SelectedItem};";
                    ExecuteNonQuery(cmd);
                    rozp = rozp.AddDays(7);
                }
                DisplayAlert("Zmiana rezerwacji", "Zapisano rezerwacje! Dodatkowe szczegóły (np. mikrofon) należy uzupełnić ręcznie.", "OK");
                Navigation.PopAsync();
            }
        }

        private void reservationsDelete_Clicked(object sender, EventArgs e)
        {
            DateTime rozp = startDate.Date;
            DateTime koniec = endDate.Date;
            if (lession.SelectedIndex == -1)
            {
                DisplayAlert("Zmiana rezerwacji", "Wybierz numer lekcji, aby usunąć rezerwację!", "OK");
            }
            else
            {
                while (rozp <= koniec)
                {
                    string cmd = $"UPDATE daypageview " +
                        $"SET isLamps=false," +
                        $"isLaptop=false," +
                        $"isMicro=false," +
                        $"isMusic=false," +
                        $"microCount=0," +
                        $"Topic=\"\"," +
                        $"Details=\"\"," +
                        $"IsReserved=\"Wolne\"," +
                        $"ReservationName=\"\" " +
                        $"WHERE ReservationDate=\"{rozp:yyyy-MM-dd}\" and LessionNumber={lession.SelectedItem};";
                    ExecuteNonQuery(cmd);
                    rozp = rozp.AddDays(7);
                }
                DisplayAlert("Zmiana rezerwacji", "Anulowano rezerwację!", "OK");
                Navigation.PopAsync();
            }
        }

        private void executeSQL_Clicked(object sender, EventArgs e)
        {
            try
            {
                string manualSqlInput = sqlEntry.Text;
                ExecuteNonQuery(manualSqlInput);
                DisplayAlert("Polecenie SQL", "Wykonano polecenie.", "OK");

            }
            catch
            {
                DisplayAlert("Polecenie SQL", "Nie można wykonać polecenia.", "OK");
            }

        }

        private void ContentPage_SizeChanged(object sender, EventArgs e)
        {/*
            if (this.Window.Width < 1000)
                ApplyMobileLayout();
            else
                ApplyDesktopLayout();*/
            /*
            // Użyj szerokości okna (jeśli dostępna) lub szerokości strony.
            double width = this.Window?.Width ?? this.Width;

            // Progi możesz dostosować (tu 800 jak w oryginale).
            if (width > 800)
            {

                // Przy większych szerokościach przywróć domyślne wyrównania (opcjonalne).
                lbLession.HorizontalOptions = LayoutOptions.Start;
                newUserlb.HorizontalOptions = LayoutOptions.Start;
                lbMotyw.HorizontalOptions = LayoutOptions.Start;
                lbReservationCircledSince.HorizontalOptions = LayoutOptions.Start;
                lbReservationCircledTo.HorizontalOptions = LayoutOptions.Start;
                lbNau.HorizontalOptions = LayoutOptions.Start;
                lbsql.HorizontalOptions = LayoutOptions.Start;
                lbTopic.HorizontalOptions = LayoutOptions.Start;
                deleteUserlb.HorizontalOptions = LayoutOptions.Start;
            }
            else
            {
                GridUWP.IsVisible = false;
                GridAnd.IsVisible = true;

                // Dla węższych ekranów centruj etykiety tak jak w przykładzie.
                lbLession.HorizontalOptions = LayoutOptions.Center;
                newUserlb.HorizontalOptions = LayoutOptions.Center;
                lbMotyw.HorizontalOptions = LayoutOptions.Center;
                lbReservationCircledSince.HorizontalOptions = LayoutOptions.Center;
                lbReservationCircledTo.HorizontalOptions = LayoutOptions.Center;
                lbNau.HorizontalOptions = LayoutOptions.Center;
                lbsql.HorizontalOptions = LayoutOptions.Center;
                lbTopic.HorizontalOptions = LayoutOptions.Center;
                deleteUserlb.HorizontalOptions = LayoutOptions.Center;
            }*/
        }
        private void ApplyMobileLayout()
        {
            int row = 0;

            // 1. Motyw
            MoveToMainGrid(lbMotyw, row++);
            MoveToMainGrid(motywPicker, row++);

            // 2. Nowy użytkownik
            MoveToMainGrid(newUserlb, row++);
            MoveToMainGrid(newUser, row++);
            MoveToMainGrid(newUserLogin, row++);
            MoveToMainGrid(newUserPass, row++);
            MoveToMainGrid(addNewUserBtn, row++);

            // 3. Usuwanie użytkownika
            MoveToMainGrid(deleteUserlb, row++);
            MoveToMainGrid(deleteUser, row++);
            MoveToMainGrid(deleteUserBtn, row++);

            // 4. Rezerwacje cykliczne
            MoveToMainGrid(lbReservationCircled, row++);

            MoveToMainGrid(lbReservationCircledSince, row++);
            MoveToMainGrid(startDate, row++);
            MoveToMainGrid(lbReservationCircledTo, row++);
            MoveToMainGrid(endDate, row++);

            // 5. Lekcja + temat
            MoveToMainGrid(lbLession, row++);
            MoveToMainGrid(lession, row++);

            MoveToMainGrid(lbTopic, row++);
            MoveToMainGrid(topicPicker, row++);

            // 6. Nauczyciel
            MoveToMainGrid(lbNau, row++);
            MoveToMainGrid(nauPicker, row++);

            // 7. Operacje
            MoveToMainGrid(reservationsAdd, row++);
            MoveToMainGrid(reservationsDelete, row++);

            // 8. SQL
            MoveToMainGrid(lbsql, row++);
            MoveToMainGrid(sqlEntry, row++);
            MoveToMainGrid(executeSQL, row++);
        }
        private void MoveToMainGrid(View control, int row)
        {
            if (control.Parent is Layout<View> layout)
                layout.Children.Remove(control);

            if (!GridUWP.Children.Contains(control))
                GridUWP.Children.Add(control);

            GridUWP.SetRow(control, row);
            GridUWP.SetColumn(control, 0);
            GridUWP.SetColumnSpan(control, 2);
        }

        /*
        private void ApplyDesktopLayout()
        {
            // Motyw
            GridUWP.SetColumn(lbMotyw, 0);
            GridUWP.SetColumnSpan(lbMotyw, 1);
            GridUWP.SetRow(lbMotyw, 0);

            GridUWP.SetColumn(motywPicker, 1);
            GridUWP.SetColumnSpan(motywPicker, 1);
            GridUWP.SetRow(motywPicker, 0);

            // dodawanie nowego użytkownika – pełna szerokość
            GridUWP.SetColumn(newUserGrid, 0);
            GridUWP.SetColumnSpan(newUserGrid, 2);
            GridUWP.SetRow(newUserGrid, 1);

            // login hasło przycisk – w jednej linii (3 kolumny)
            GridUWP.SetColumn(newUserLogin, 0);
            GridUWP.SetColumnSpan(newUserLogin, 1);
            GridUWP.SetRow(newUserLogin, 2);

            GridUWP.SetColumn(newUserPass, 1);
            GridUWP.SetColumnSpan(newUserPass, 1);
            GridUWP.SetRow(newUserPass, 2);

            GridUWP.SetColumn(addNewUserBtn, 2);
            GridUWP.SetColumnSpan(addNewUserBtn, 1);
            GridUWP.SetRow(addNewUserBtn, 2);

            // Usuwanie użytkownika
            GridUWP.SetColumn(deleteUserlb, 0);
            GridUWP.SetColumnSpan(deleteUserlb, 1);
            GridUWP.SetRow(deleteUserlb, 3);

            GridUWP.SetColumn(deleteUserGrid, 1);
            GridUWP.SetColumnSpan(deleteUserGrid, 1);
            GridUWP.SetRow(deleteUserGrid, 3);

            // Rezerwacje cykliczne
            GridUWP.SetColumn(lbReservationCircled, 0);
            GridUWP.SetColumnSpan(lbReservationCircled, 2);
            GridUWP.SetRow(lbReservationCircled, 4);

            // Data od
            GridUWP.SetColumn(gridStartDate, 0);
            GridUWP.SetColumnSpan(gridStartDate, 1);
            GridUWP.SetRow(gridStartDate, 5);

            // Data do
            GridUWP.SetColumn(gridEndDate, 1);
            GridUWP.SetColumnSpan(gridEndDate, 1);
            GridUWP.SetRow(gridEndDate, 5);

            // Lekcja
            GridUWP.SetColumn(gridLession, 0);
            GridUWP.SetColumnSpan(gridLession, 1);
            GridUWP.SetRow(gridLession, 6);

            // Temat
            GridUWP.SetColumn(gridTopic, 1);
            GridUWP.SetColumnSpan(gridTopic, 1);
            GridUWP.SetRow(gridTopic, 6);

            // Nauczyciel
            GridUWP.SetColumn(gridNau, 0);
            GridUWP.SetColumnSpan(gridNau, 1);
            GridUWP.SetRow(gridNau, 7);

            // dodatnie / usuwanie rezerwacji
            GridUWP.SetColumn(gridOperation, 1);
            GridUWP.SetColumnSpan(gridOperation, 1);
            GridUWP.SetRow(gridOperation, 7);

            // SQL – pełna szerokość
            GridUWP.SetColumn(gridSql, 0);
            GridUWP.SetColumnSpan(gridSql, 2);
            GridUWP.SetRow(gridSql, 8);
        }
        */

    }
}