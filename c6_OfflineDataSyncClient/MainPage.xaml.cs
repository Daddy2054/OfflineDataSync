
using CommunityToolkit.Maui.Core.Platform;
using c6_OfflineDataSyncClient.Model;
namespace c6_OfflineDataSyncClient
{
    public partial class MainPage : ContentPage
    {
		public MainPage()
		{

			// Place this in your app's startup logic (e.g., App.xaml.cs or MainPage.xaml.cs)
			using (var context = new LocalAppDbContext())
			{
				context.Database.EnsureCreated();
			}
			InitializeComponent();
        }

        private void OnAddClicked(object sender, EventArgs e)
        {
            newBlogEntry.HideKeyboardAsync(CancellationToken.None);
        }
    }

}
