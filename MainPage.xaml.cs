namespace WeatherClient;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void btnRefresh_Clicked(object sender, EventArgs e)
    {
        // Проверка на пустое поле
        if (string.IsNullOrWhiteSpace(txtPostalCode.Text))
        {
            await DisplayAlert(
                "Ошибка",
                "Введите почтовый индекс.",
                "ОК");

            return;
        }

        // Блокируем кнопку во время загрузки
        btnRefresh.IsEnabled = false;
        actIsBusy.IsRunning = true;

        try
        {
            // Получаем данные о погоде
            BindingContext =
                await Services.WeatherServer.GetWeather(
                    txtPostalCode.Text);
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Ошибка",
                $"Не удалось получить данные.\n{ex.Message}",
                "ОК");
        }

        // Возвращаем интерфейс в рабочее состояние
        btnRefresh.IsEnabled = true;
        actIsBusy.IsRunning = false;
    }
}