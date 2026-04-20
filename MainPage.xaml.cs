namespace UDP_Server
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
            My_Server.OnLog += (message) =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    LogEditor.Text += message + "\n";
                });
            };
        }

        private void OnStartClicked(object? sender, EventArgs e)
        {

            Task.Run(() => new My_Server().RunAsync());
            StartBtn.IsEnabled = false;

        }


        //private void OnCounterClicked(object? sender, EventArgs e)
        //{
        //    count++;

        //    if (count == 1)
        //        CounterBtn.Text = $"Clicked {count} time";
        //    else
        //        CounterBtn.Text = $"Clicked {count} times";

        //    SemanticScreenReader.Announce(CounterBtn.Text);
        //}
    }
}
