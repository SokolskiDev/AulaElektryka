using Android.App;
using Android.OS;
using Android.Content;
using Android.Runtime;

namespace Aula_w_Elektryku
{
    [Application]
    public class MainApplication : MauiApplication
    {
        public MainApplication(IntPtr handle, JniHandleOwnership ownership)
            : base(handle, ownership)
        {
        }
        public override void OnCreate()
        {
            base.OnCreate();

            var intent = new Intent(this, typeof(DbNotificationService));
            StartForegroundService(intent);
        }

        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}
