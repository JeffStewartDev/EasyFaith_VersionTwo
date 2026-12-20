using EasyFaith_Bootstrap.Components.Filter;
using EasyFaith_Bootstrap.Components.Model;
using System.Net.Http.Json;

namespace EasyFaith_Bootstrap.Components.Service
{
    public class ReligiousTextLanguageService
    {

        public IEnumerable<ReligiousTextLanguage> Context { get; set; } = [];

        protected async Task LoadContext(HttpClient Http)
        {

            try
            {
            Context = await Http.GetFromJsonAsync<IEnumerable<ReligiousTextLanguage>>("assets/data/db-export/Religious_Text_Language.json") ?? [];

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error Loading JSON: {ex.Message}");
            }

        }

        public async Task<IEnumerable<ReligiousTextLanguage>> GetAsync(ReligiousTextLanguageFilter filter, HttpClient Http)
        {

            if (!Context.Any())
            {
                await LoadContext(Http);
            }
            IEnumerable<ReligiousTextLanguage> _result = Context;


            if (filter.Id != null)
            {
                _result = _result.Where(x => x.Id == filter.Id);
            }



            return _result;
        }
        protected const string ContextString = "";
    }
}
