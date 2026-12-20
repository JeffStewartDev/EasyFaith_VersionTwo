using EasyFaith_Bootstrap.Components.Filter;
using EasyFaith_Bootstrap.Components.Model;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;

namespace EasyFaith_Bootstrap.Components.Service
{
    public class ReligiousTextVersionService
    {
        public IEnumerable<ReligiousTextVersion> Context { get; set; } = [];

        protected async Task LoadContext(HttpClient Http)
        {
            try
            {
            Context = await Http.GetFromJsonAsync<IEnumerable<ReligiousTextVersion>>("assets/data/db-export/Religious_Text_Version.json") ?? [];

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error Loading JSON: {ex.Message}");
            }
        }

        public async Task<IEnumerable<ReligiousTextVersion>> GetAsync(ReligiousTextVersionFilter filter, HttpClient Http)
        {

            if (!Context.Any())
            {
                await LoadContext(Http);
            }
            IEnumerable<ReligiousTextVersion> _result = Context;


            if (filter.Id != null)
            {
                _result = _result.Where(x => x.Id == filter.Id);
            }

            if (filter.ReligiousTextCategoryId != null)
            {
                _result = _result.Where(x => x.ReligiousTextCategoryId == filter.ReligiousTextCategoryId);
            }



            return _result;
        }
        protected const string ContextString = "";
    }
}
