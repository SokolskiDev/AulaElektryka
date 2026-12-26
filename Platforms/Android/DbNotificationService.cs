#if ANDROID

using Android.App;
using Android.Content;
using Android.Net;
using Android.OS;
using MySqlConnector;
using Plugin.LocalNotification;
using System.Net.Sockets;

[Service(ForegroundServiceType = Android.Content.PM.ForegroundService.TypeDataSync)]
public class DbNotificationService : Service
{
    private CancellationTokenSource _cts;
    private bool _running = false;
    //private Preferences _preferences = new Preferences();

    // 🔧 KONFIG
    private const string DB_HOST = "";
    //private string DB_HOST = _preferences.DatabaseIPAlter;
    private const int DB_PORT = 3306;
    private string DB_USER = "";
    private string DB_PASS = "";
    private string DB_NAME = "aulareservations";

    private int _lastId = 0;
    private bool _serverAvailable = false;

    public override IBinder OnBind(Intent intent) => null;

    public override StartCommandResult OnStartCommand(Intent intent, StartCommandFlags flags, int startId)
    {
        if (_running) return StartCommandResult.Sticky;

        _running = true;
        _cts = new CancellationTokenSource();

        StartForeground(1, CreateNotification());

        RegisterNetworkCallback();

        Task.Run(MainLoop);

        return StartCommandResult.Sticky;
    }

    // 🔌 nasłuch zmiany sieci
    private void RegisterNetworkCallback()
    {
        var cm = (ConnectivityManager)GetSystemService(ConnectivityService);
        var request = new NetworkRequest.Builder().Build();

        cm.RegisterNetworkCallback(request, new NetCallback(async () =>
        {
            _serverAvailable = await IsServerReachable();
        }));
    }

    // 🔁 główna pętla (optymalna)
    private async Task MainLoop()
    {
        while (!_cts.IsCancellationRequested)
        {
            if (!_serverAvailable)
            {
                _serverAvailable = await IsServerReachable();
                await Task.Delay(5000);
                continue;
            }

            await CheckDatabase();

            await Task.Delay(10000); // 🔥 optymalny polling
        }
    }

    // 🧠 sprawdzanie IP (bez HTTP!)
    private async Task<bool> IsServerReachable()
    {
        try
        {
            using var client = new TcpClient();
            var task = client.ConnectAsync(DB_HOST, DB_PORT);

            var timeout = Task.Delay(3000);

            var completed = await Task.WhenAny(task, timeout);

            return completed == task && client.Connected;
        }
        catch
        {
            return false;
        }
    }

    // 🗄️ MySQL direct
    private async Task CheckDatabase()
    {
        try
        {
            Console.WriteLine("=============== Sprawdzenie powiadomień =============== ");
            var connStr =
                $"server={DB_HOST};user={DB_USER};password={DB_PASS};database={DB_NAME};";

            using var conn = new MySqlConnection(connStr);
            await conn.OpenAsync();

            var cmd = new MySqlCommand(
                "SELECT NotifyText FROM notifications",
                conn
            );

            //cmd.Parameters.AddWithValue("@id", _lastId);

            using var reader = await cmd.ExecuteReaderAsync();
            Console.WriteLine("=============== Odczyt tabeli powiadomień =============== ");

            while (await reader.ReadAsync())
            {
                //var id = reader.GetInt32("id");
                var msg = reader.GetString("NotifyText");

                ShowNotification(msg);
                //_lastId = id;
            }
            var cmd1 = new MySqlCommand(
                "Delete FROM notifications",
                conn
            );
            await conn.CloseAsync();
            conn.Open();
            cmd1.ExecuteNonQuery();
            conn.Close();
        }
        catch
        {
            _serverAvailable = false; // 🔥 jeśli padło → stop spamowania
        }
    }

    private void ShowNotification(string msg)
    {
        Console.WriteLine("=============== Nowe powiadomienie =============== ");
        var request = new NotificationRequest
        {
            NotificationId = new Random().Next(),
            Title = "Nowa rezerwacja",
            Description = msg
        };

        LocalNotificationCenter.Current.Show(request);
    }

    private Notification CreateNotification()
    {
        var channelId = "db_service";

        var manager = (NotificationManager)GetSystemService(NotificationService);

        if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
        {
            var channel = new NotificationChannel(
                channelId,
                "DB Monitoring",
                NotificationImportance.Low);

            manager.CreateNotificationChannel(channel);
        }

        return new Notification.Builder(this, channelId)
            .SetContentTitle("Monitoring bazy aktywny")
            .SetSmallIcon(Aula_w_Elektryku.Resource.Mipmap.appicon)
            .Build();
    }

    public override void OnDestroy()
    {
        _cts?.Cancel();
        _running = false;
        base.OnDestroy();
    }
}

// 🔌 callback sieci
public class NetCallback : ConnectivityManager.NetworkCallback
{
    private readonly Func<Task> _onChange;

    public NetCallback(Func<Task> onChange)
    {
        _onChange = onChange;
    }

    public override void OnAvailable(Network network)
    {
        _ = _onChange.Invoke();
    }

    public override void OnLost(Network network)
    {
        _ = _onChange.Invoke();
    }
}
/*
namespace Aula_w_Elektryku.Platforms.Android
{
    
}*/
#endif