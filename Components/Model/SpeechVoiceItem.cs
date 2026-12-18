using System.Text.Json;

namespace EasyFaith_Bootstrap.Components.Model
{
    public class SpeechVoiceItem
    {
        public bool? Default { get; set; }

        public string? Lang { get; set; }

        public bool? IsLocalService { get; set; }

        public string? Name { get; set; }

        public string? VoiceUri { get; set; }
        public JsonDocument? VoiceItem { get; set; }
    }
}
