namespace TelaDeLoginAtividade;

public partial class MainPage : ContentPage
{
    public int tentativas = 0;
    private const int LimiteDeTentativas = 3;

    public MainPage()
    {
        InitializeComponent();
    }
    public async void Entrar(object sender, EventArgs e)
    {
        string login = EntryLogin.Text;
        string senha = EntrySenha.Text;
        string loginCorreto = "admin";
        string senhaCorreta = "123";

        if (tentativas >= LimiteDeTentativas)
        {
            await DisplayAlert("Bloqueado", "Você excedeu o número de tentativas. Aguarde para tentar novamente.", "OK");
            return;
        }

        if (login == loginCorreto && senha == senhaCorreta)
        {
            tentativas = 0; 
            await DisplayAlert("Sucesso", "Login efetuado com sucesso!", "OK");
        }
        else
        {
            tentativas++;

            int restantes = LimiteDeTentativas - tentativas;

            if (restantes > 0)
            {
                await DisplayAlert("Erro", $"Login inválido! Tentativas restantes: {restantes}", "OK");
            }
            else
            {
                await DisplayAlert("Bloqueado", "Você errou 3 vezes e foi bloqueado.", "OK");
                ((Button)sender).IsEnabled = false;
            }
        }
    }
}
