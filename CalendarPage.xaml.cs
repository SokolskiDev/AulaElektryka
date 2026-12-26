using Aula_w_Elektryku.Models;
using Aula_w_Elektryku.ViewModels;
using MySqlConnector;
using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using Microsoft.Maui.Storage;

namespace Aula_w_Elektryku
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CalendarPage : ContentPage
    {

        public ObservableCollection<CalendarView> Weeks { get; set; }
        CalendarView cv;
        public string Username;
        public int Admin;
        Preferences prefs = new Preferences();
        public CalendarPage(string username, int isAdmin)
        {
            InitializeComponent();
            //ConfigureAtStartUp();
            Username = username;
            Admin = isAdmin;
            Weeks = new ObservableCollection<CalendarView>();
            cv = new CalendarView
            {
                Month = DateTime.Now.Month,
                Year = DateTime.Now.Year,
            };
            ChangeMonth(cv.Month, cv.Year);
            monthLabel.Text = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(DateTime.Now.Month)) + " " + DateTime.Now.Year;
            BindingContext = this;
        }

        private void calendar_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //loading.IsVisible = true;
            if (e.CurrentSelection.Count != 0)
                if (e.CurrentSelection[0] is CalendarView txt && txt.Day != 0)
                {
                    Navigation.PushAsync(new DayPage(DateTime.Parse(txt.Day + " " + monthLabel.Text), Username, Admin));//2023-05-22
                }
            
            //loading.IsVisible = false;

        }
        private void ChangeMonth(int month, int year)//zablokować overflow miesiecy >12
        {
            if (month > 12) {
                cv.Month = 1; 
                cv.Year = year + 1;
            }
            if (month < 1) { 
                cv.Month = 12;
                cv.Year = year - 1;
            }
            Weeks.Clear();
            month = cv.Month;
            year = cv.Year;
            for (int i = 1; i < DateTime.DaysInMonth(year, month) + 1; i++)
            {
                DateTime dt = new DateTime(year, month, i);
                if (dt.DayOfWeek == DayOfWeek.Sunday || dt.DayOfWeek == DayOfWeek.Saturday)
                    continue;
                if (i == 1)
                {
                    for (int j = 0; j < (int)dt.DayOfWeek - 1; j++)
                    {
                        Weeks.Add(new CalendarView { Vis = false });
                    }
                    Weeks.Add(new CalendarView { Day = i , CountLessions = Convert.ToDouble(CountLessions(dt.ToString("yyyy-MM-dd"))/10.0)});
                }
                else
                {
                    Weeks.Add(new CalendarView { Day = i , CountLessions = Convert.ToDouble(CountLessions(dt.ToString("yyyy-MM-dd"))/10.0)});
                }
            }
            monthLabel.Text = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(
                CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month)) + " " + year;

        }

        private void previousMonth_Clicked(object sender, EventArgs e)
        {
            lbLoading.IsVisible = true;
            ChangeMonth(--cv.Month, cv.Year);
            lbLoading.IsVisible = false;
        }

        private void nextMonth_Clicked(object sender, EventArgs e)
        {
            ChangeMonth(++cv.Month, cv.Year);
        }

        //powiadomienia
        /*
        private void ConfigureAtStartUp()
        {
            if (Device.RuntimePlatform == Device.Android)
            {
                MessagingCenter.Subscribe<StopServiceMessage>(this, "ServiceStopped", message => {
                    Device.BeginInvokeOnMainThread(() => {
                    });
                }); 
                MessagingCenter.Subscribe<StartServiceMessage>(this, "ServiceStarted", message => {
                    Device.BeginInvokeOnMainThread(() => {
                    });
                });
                if (prefs.NotificationServiceRunning", false) == true)
                {
                    //StartService();
                }
            }
        }*/
        protected override void OnAppearing()
        {
            calendar.SelectedItem = null;
            /*
            var permission = await Xamarin.Essentials.Permissions.RequestAsync<Xamarin.Essentials.Permissions.>();

            if (permission == Xamarin.Essentials.PermissionStatus.Denied)
            {
                // TODO Let the user know they need to accept
                return;
            }

            else if (Device.RuntimePlatform == Device.Android)
            {
                if (prefs.NotificationServiceRunning", false) == false)
                {
                    StartService();
                }
                else
                {
                    StopService();
                }
            }*/
        }/*
        public void StartService()
        {
            var startServiceMessage = new StartServiceMessage();
            MessagingCenter.Send(startServiceMessage, "ServiceStarted");
            Preferences.Set("NotificationServiceRunning", true);
        }

        public void StopService()
        {
            var stopServiceMessage = new StopServiceMessage();
            MessagingCenter.Send(stopServiceMessage, "ServiceStopped");
            Preferences.Set("NotificationServiceRunning", false);

        }*/
        private void settings_Clicked(object sender, EventArgs e)
        {
            Navigation.PushAsync(new SettingsPage(Username, Admin));
        }

        private int CountLessions(string date)
        {
            return ExecuteScalar($"SELECT COUNT(IsReserved) FROM `daypageview` where ReservationDate=\"{date}\" and IsReserved=\"Zajęte przez\";");
        }
        private int ExecuteScalar(string query)
        {
            DB dB = new DB();
            try
            {
                return dB.DatabaseOperationInt(query);
            }
            catch
            {
                if (!string.IsNullOrWhiteSpace(dB.errorDialog))
                    DisplayAlert(dB.errorTitle, dB.errorDialog, dB.errorOkButton);
                return 0;
            }
        }
    }
    
}