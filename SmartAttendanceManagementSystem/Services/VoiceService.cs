using System;
using System.Speech.Synthesis;
using System.Threading.Tasks;
using SmartAttendanceManagementSystem.Database;

namespace SmartAttendanceManagementSystem.Services
{
    public class VoiceService
    {
        private SpeechSynthesizer synthesizer;
        private SettingsRepository settingsRepo;

        public VoiceService()
        {
            synthesizer = new SpeechSynthesizer();
            settingsRepo = new SettingsRepository();
        }

        public void Speak(string text)
        {
            var settings = settingsRepo.GetSettings();
            if (settings.VoiceEnabled)
            {
                Task.Run(() =>
                {
                    try
                    {
                        synthesizer.Speak(text);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Voice output error: " + ex.Message);
                    }
                });
            }
        }
    }
}
