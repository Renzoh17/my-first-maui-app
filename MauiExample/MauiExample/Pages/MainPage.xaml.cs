namespace MauiExample.Pages;

public partial class MainPage : ContentPage
{

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnMostrarMsjClicked(object? sender, EventArgs e)
    {
        try
        {
            Task.Run(async () => { 
            using var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Get, "https://zqvm9twn-7065.brs.devtunnels.ms/api/Pruebas");
            var response = await client.SendAsync(request);
            var responseString = response.Content.ReadAsStringAsync().Result;
            Dispatcher.Dispatch(() =>
                {
                    LbMsj.Text = responseString;
                });
            });
        }
        catch (Exception ex)
        {
            LbMsj.Text = ex.Message;
        }
    }
}
