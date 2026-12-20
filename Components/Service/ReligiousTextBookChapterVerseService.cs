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
        protected async Task<IEnumerable<ReligiousTextBookChapterVerse>> GetContext(ReligiousTextBookChapterVerseFilter filter, HttpClient Http)
        {
            return await Http.GetFromJsonAsync<IEnumerable<ReligiousTextBookChapterVerse>>($"assets/data/db-export/Export_RTBCId_{filter.RtbcId}.json") ?? [];
        }

        public async Task<IEnumerable<ReligiousTextBookChapterVerse>> GetAsync(ReligiousTextBookChapterVerseFilter filter, HttpClient Http)
        {
            IEnumerable<ReligiousTextBookChapterVerse> _result = [];

            try
            {
                _result = await GetContext(filter, Http);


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

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error Loading JSON: {ex.Message}");
            }

            return _result;
        }
    }
}
