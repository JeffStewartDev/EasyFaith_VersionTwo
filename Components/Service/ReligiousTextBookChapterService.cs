using EasyFaith_Bootstrap.Components.Filter;
using EasyFaith_Bootstrap.Components.Model;
using System.Net.Http.Json;
using static System.Net.WebRequestMethods;

namespace EasyFaith_Bootstrap.Components.Service
{
    public class ReligiousTextBookChapterService
    {

        public IEnumerable<ReligiousTextBookChapter> Context { get; set; } = [];

        protected async Task LoadContext(ReligiousTextBookChapterFilter filter, HttpClient Http)
        {
            try
            {
                //Context = await Http.GetFromJsonAsync<IEnumerable<ReligiousTextBookChapter>>("assets/data/db-export/Religious_Text_Book_Chapter.json") ?? [];
                Context = await Http.GetFromJsonAsync<IEnumerable<ReligiousTextBookChapter>>($"assets/data/db-export/Export_RTVLBId_{filter.RtvlbId}.json") ?? [];

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error Loading JSON: {ex.Message}");
            }

        }

        public async Task<IEnumerable<ReligiousTextBookChapter>> GetAsync(ReligiousTextBookChapterFilter filter, HttpClient Http)
        {

            await LoadContext(filter, Http);
            IEnumerable<ReligiousTextBookChapter> _result = Context;


            if (filter.Id != null)
            {
                _result = _result.Where(x => x.Id == filter.Id);
            }

            if (filter.TotalVerses != null)
            {
                _result = _result.Where(x => x.TotalVerses == filter.TotalVerses);
            }

            if (filter.RtvlbId != null)
            {
                _result = _result.Where(x => x.RtvlbId == filter.RtvlbId);
            }

            if (filter.Number != null)
            {
                _result = _result.Where(x => x.Number == filter.Number);
            }



            return _result;
        }

    }
}
