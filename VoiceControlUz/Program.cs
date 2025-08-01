using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.CognitiveServices.Speech;

class Program
{
    static async Task Main(string[] args)
    {
        var config = SpeechConfig.FromSubscription("YOUR_AZURE_KEY", "YOUR_REGION");
        config.SpeechRecognitionLanguage = "uz-UZ";

        using var recognizer = new SpeechRecognizer(config);

        Console.WriteLine("Ovozli buyruq bering (o‘zbek tilida):");

        while (true)
        {
            Console.WriteLine("Buyruq ayting...");
            var result = await recognizer.RecognizeOnceAsync();

            if (result.Reason == ResultReason.RecognizedSpeech)
            {
                string command = result.Text.ToLower();
                Console.WriteLine($"Siz dedingiz: {command}");
                ProcessCommand(command);
            }
            else if (result.Reason == ResultReason.NoMatch)
            {
                Console.WriteLine("Ovoz aniqlanmadi. Iltimos, qayta urining.");
            }
            else if (result.Reason == ResultReason.Canceled)
            {
                Console.WriteLine("Xatolik yuz berdi.");
            }
        }
    }

    static void ProcessCommand(string command)
    {
        if (command.Contains("notepadni och") || command.Contains("notebookni och"))
        {
            Process.Start("notepad.exe");
        }
        else if (command.Contains("brauzerni och") || command.Contains("google och"))
        {
            Process.Start("chrome.exe");
        }
        else if (command.Contains("matn faylini och"))
        {
            Process.Start("example.txt");
        }
        else if (command.Contains("kompyuterni o‘chir") || command.Contains("kompyuterni o'chir"))
        {
            Process.Start("shutdown", "/s /t 1");
        }
        else if (command.Contains("kompyuterni qayta yukla"))
        {
            Process.Start("shutdown", "/r /t 1");
        }
        else if (command.Contains("chiq") || command.Contains("dasturdan chiq"))
        {
            Console.WriteLine("Dasturdan chiqilmoqda.");
            Environment.Exit(0);
        }
        else
        {
            Console.WriteLine("Buyruq topilmadi: " + command);
        }
    }
}