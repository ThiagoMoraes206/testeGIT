namespace MoviesFullstackTerca.api.Services;
public static class RecaptchaService
{
    private static readonly HttpClient httpClient = new HttpClient();

    public CaptchaClient(HttpClient httpClient)
    {
        _httpclient
    }

    public static async Task<(bool isValid, string reason)> ValidateToken(string token, string expectedAction)
    {
        //Adicionar o resto do código para validar o token do reCAPTCHA aqui
        //==================================================
        if (string.IsNullOrEmpty(token))
        {
            throw new ArgumentNullException(nameof(token));
        }

        try
        {
            var content = new 
        }
        //==================================================

        return (true, "OK");
    }
}

public class RecaptchaResponse
{
    public bool success { get; set; } 
    public double score {get; set;} 
    public string action { get; set; } = string.Empty;
    public string challenge_ts { get; set; } = string.Empty;
    public string hostname { get; set; } = string.Empty;

}

