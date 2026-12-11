namespace Translator;

internal static class Program
{
    /// <summary>
    /// Uygulamanın giriş noktası.
    /// İsteğe bağlı argümanlar (deneme kolaylığı): [metin] [kaynakDilKodu] [hedefDilKodu]
    /// Örnek: YMH219-Translator.exe "Good morning" en tr
    /// </summary>
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        // Yakalanmamış bir hata olursa uygulama kapanmasın; kullanıcıya gösterilsin.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
            MessageBox.Show(e.Exception.Message, "Beklenmeyen hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

        Application.Run(new AnaForm(
            args.ElementAtOrDefault(0),
            args.ElementAtOrDefault(1),
            args.ElementAtOrDefault(2)));
    }
}
