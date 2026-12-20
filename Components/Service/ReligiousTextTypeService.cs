using EasyFaith_Bootstrap.Components.Filter;
using EasyFaith_Bootstrap.Components.Model;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;

namespace EasyFaith_Bootstrap.Components.Service
{
    public class ReligiousTextTypeService
    {
        public IEnumerable<ReligiousTextType> Context { get; set; } = [];

        protected async Task LoadContext(HttpClient Http)
        {
            try
            {
            Context = await Http.GetFromJsonAsync<IEnumerable<ReligiousTextType>>("assets/data/db-export/Religious_Text_Type.json") ?? [];

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error Loading JSON: {ex.Message}");
            }


        }

        public async Task<IEnumerable<ReligiousTextType>> GetAsync(ReligiousTextTypeFilter filter, HttpClient Http)
        {

            if (!Context.Any())
            {
                await LoadContext(Http);
            }

            IEnumerable<ReligiousTextType> _result = Context;


            if (filter.Id != null)
            {
                _result = _result.Where(x => x.Id == filter.Id);
            }

            if (filter.Ids != null)
            {
                _result = _result.Where(x => filter.Ids.Contains(x.Id));
            }



            return _result;
        }
    }
}
