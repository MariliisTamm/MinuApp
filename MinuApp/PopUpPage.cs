namespace MinuApp;

public class PopUpPage : ContentPage
{
	public PopUpPage()
	{
        Title = "PopUp teated";

        // 1. Loome neli nuppu
        Button alertButton = new Button { Text = "Teade" };
        alertButton.Clicked += AlertButton_Clicked;

        Button alertYesNoButton = new Button { Text = "Jah või ei" };
        alertYesNoButton.Clicked += AlertYesNoButton_Clicked;

        Button alertListButton = new Button { Text = "Valik" };
        alertListButton.Clicked += AlertListButton_Clicked;

        Button alertQuestButton = new Button { Text = "Küsimus" };
        alertQuestButton.Clicked += AlertQuestButton_Clicked;

        // 2. Paigutame nupud üksteise alla + sinu navigatsiooniriba kõige alla
        Content = new VerticalStackLayout
        {
            Spacing = 20,
            Padding = new Thickness(20, 50, 20, 0),
            Children =
            {
                alertButton,
                alertYesNoButton,
                alertListButton,
                alertQuestButton,
                StartPage.LooNavigatsioon(Navigation, -1)
            }
        };
    }
    // Siia alla lisame kohe ükshaaval nuppude meetodid!
    // 1. Lihtne teade
    private async void AlertButton_Clicked(object? sender, EventArgs e)
    {
        await DisplayAlertAsync(
            "Teade", 
            "Teil on uus teade", 
            "OK");
    }

    // 2. Jah või ei kinnitus
    private async void AlertYesNoButton_Clicked(object? sender, EventArgs e)
    {
        bool result = await DisplayAlertAsync(
            "Kinnitus", 
            "Kas oled kindel?", 
            "Olen kindel", 
            "Ei ole kindel");
        await DisplayAlertAsync(
            "Teade", 
            "Teie valik on: " + (result ? "Jah" : "Ei"), 
            "OK");
    }

    // 3. Valikute loend
    private async void AlertListButton_Clicked(object? sender, EventArgs e)
    {
        string action = await DisplayActionSheetAsync(
            "Mida teha?", 
            "Loobu", 
            "Kustutada", 
            "Tantsida", 
            "Laulda", 
            "Joonestada");

        if (action != null && action != "Loobu")
        {
            await DisplayAlertAsync(
                "Valik", 
                "Sa valisid tegevuse: " + action, 
                "OK");
        }
    }

    // 4. Küsimus / sisestusaken
    private async void AlertQuestButton_Clicked(object? sender, EventArgs e)
    {
        string result1 = await DisplayPromptAsync(
            "Küsimus", 
            "Kuidas läheb?", 
            placeholder: "Tore!");
        string result2 = await DisplayPromptAsync(
            "Vasta", 
            "Millega võrdub 5 + 5?", 
            initialValue: "10", 
            maxLength: 2, 
            keyboard: Keyboard.Numeric);
    }

}