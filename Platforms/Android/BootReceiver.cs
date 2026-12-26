#if ANDROID

using Android.App;
using Android.Content;

namespace Aula_w_Elektryku.Platforms.Android
{
    [BroadcastReceiver(Enabled = true, Exported = true)]
    [IntentFilter(new[] { Intent.ActionBootCompleted })]
    public class BootReceiver : BroadcastReceiver
    {
        public override void OnReceive(Context context, Intent intent)
        {
            if (intent.Action == Intent.ActionBootCompleted)
            {
                var serviceIntent = new Intent(context, typeof(DbNotificationService));
                context.StartForegroundService(serviceIntent);
            }
        }
    }
}

#endif