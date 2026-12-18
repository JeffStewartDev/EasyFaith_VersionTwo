using EasyFaith_Bootstrap.Components.Filter;
using EasyFaith_Bootstrap.Components.Model;
using System.Net.Http.Json;

namespace EasyFaith_Bootstrap.Components.Service
{
    public class ReligiousTextBookService
    {
        public IEnumerable<ReligiousTextBook> Context { get; set; } = [];

        protected async Task LoadContext(HttpClient Http)
        {

            try
            {
            Context = await Http.GetFromJsonAsync<IEnumerable<ReligiousTextBook>>("assets/data/IEnumerable_ReligiousTextBook.json") ?? [];

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error Loading JSON: {ex.Message}");
            }

        }

        public async Task<IEnumerable<ReligiousTextBook>> GetAsync(ReligiousTextBookFilter filter, HttpClient Http)
        {

            if (!Context.Any())
            {
                await LoadContext(Http);
            }
            IEnumerable<ReligiousTextBook> _result = Context;


            if (filter.Id != null)
            {
                _result = _result.Where(x => x.Id == filter.Id);
            }

            if (filter.ChapterCount != null)
            {
                _result = _result.Where(x => x.ChapterCount == filter.ChapterCount);
            }

            if (filter.VerseCount != null)
            {
                _result = _result.Where(x => x.VerseCount == filter.VerseCount);
            }

            if (filter.SortOrder != null)
            {
                _result = _result.Where(x => x.SortOrder == filter.SortOrder);
            }



            return _result;
        }
    }
}
