using EasyFaith_Bootstrap.Components.Filter;
using EasyFaith_Bootstrap.Components.Model;
using System.Net.Http.Json;

namespace EasyFaith_Bootstrap.Components.Service
{
    public class ReligiousTextVersionLanguageBookService
    {
        public IEnumerable<ReligiousTextVersionLanguageBook> Context { get; set; } = [];        

        protected async Task LoadContext(HttpClient Http)
        {

            try
            {
            Context = await Http.GetFromJsonAsync<IEnumerable<ReligiousTextVersionLanguageBook>>("assets/data/db-export/Religious_Text_Version_Language_Book.json") ?? [];

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error Loading JSON: {ex.Message}");
            }

        }

        public async Task<IEnumerable<ReligiousTextVersionLanguageBook>> GetAsync(ReligiousTextVersionLanguageBookFilter filter, HttpClient Http)
        {

            if (!Context.Any())
            {
                await LoadContext(Http);
            }

            IEnumerable<ReligiousTextVersionLanguageBook> _result = Context;


            if (filter.Id != null)
            {
                _result = _result.Where(x => x.Id == filter.Id);
            }

            if (filter.ReligiousTextLanguageId != null)
            {
                _result = _result.Where(x => x.ReligiousTextLanguageId == filter.ReligiousTextLanguageId);
            }

            if (filter.ReligiousTextVersionId != null)
            {
                _result = _result.Where(x => x.ReligiousTextVersionId == filter.ReligiousTextVersionId);
            }

            if (filter.BookId != null)
            {
                _result = _result.Where(x => x.BookId == filter.BookId);
            }

            return _result;
        }

    }
}
