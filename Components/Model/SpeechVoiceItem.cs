using System.Text;
using System.Text.Json;

namespace EasyFaith_Bootstrap.Components.Model
{
    public class SpeechVoiceItem
    {
        public bool? Default { get; set; }

        public string? lang { get; set; }

        public bool? localService { get; set; }

        public string? name { get; set; }

        public string? voiceURI { get; set; }
        public JsonDocument? voiceValue { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new();
            sb.Append(name);
            if (localService != null && !localService.Value)
            {
                sb.Append($" (Online) ");
            }
            return sb.ToString();
        }
    }
}
