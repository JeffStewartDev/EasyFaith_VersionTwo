using EasyFaith_Bootstrap.Components.Filter;
using EasyFaith_Bootstrap.Components.Model;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using System.Text.Json;
using static System.Net.WebRequestMethods;

namespace EasyFaith_Bootstrap.Components.Service
{
    public class ReligiousTextBookChapterVerseService
    {
        public IEnumerable<ReligiousTextBookChapterVerse> Context { get; set; } = [];

        protected async Task LoadContext(HttpClient Http)
        {
            try
            {
            Context = await Http.GetFromJsonAsync<IEnumerable<ReligiousTextBookChapterVerse>>("assets/data/IEnumerable_ReligiousTextBookChapterVerse.json") ?? [];

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error Loading JSON: {ex.Message}");
            }

        }

        public async Task<IEnumerable<ReligiousTextBookChapterVerse>> GetAsync(ReligiousTextBookChapterVerseFilter filter, HttpClient Http)
        {

            if (!Context.Any())
            {
                await LoadContext(Http);
            }
            IEnumerable<ReligiousTextBookChapterVerse> _result = Context;


            if (filter.Id != null)
            {
                _result = _result.Where(x => x.Id == filter.Id);
            }

            if (filter.Ids != null)
            {
                _result = _result.Where(x => filter.Ids.Contains(x.Id));
            }

            if (filter.Number != null)
            {
                _result = _result.Where(x => x.Number == filter.Number);
            }

            if (filter.RtbcId != null)
            {
                _result = _result.Where(x => x.RtbcId == filter.RtbcId);
            }




            return _result;
        }
    }
}
