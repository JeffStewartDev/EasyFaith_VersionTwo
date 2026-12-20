using EasyFaith_Bootstrap.Components.Filter;
using EasyFaith_Bootstrap.Components.Model;
using System.Net.Http.Json;

namespace EasyFaith_Bootstrap.Components.Service
{
    public class ReligiousTextCategoryService
    {
        public IEnumerable<ReligiousTextCategory> Context { get; set; } = [];

        protected async Task LoadContext(HttpClient Http)
        {

            try
            {
            Context = await Http.GetFromJsonAsync<IEnumerable<ReligiousTextCategory>>("assets/data/db-export/Religious_Text_Category.json") ?? [];

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error Loading JSON: {ex.Message}");
            }

        }

        public async Task<IEnumerable<ReligiousTextCategory>> GetAsync(ReligiousTextCategoryFilter filter, HttpClient Http)
        {

            if (!Context.Any())
            {
                await LoadContext(Http);
            }
            IEnumerable<ReligiousTextCategory> _result = Context;


            if (filter.Id != null)
            {
                _result = _result.Where(x => x.Id == filter.Id);
            }

            if (filter.ReligiousTextTypeId != null)
            {
                _result = _result.Where(x => x.ReligiousTextTypeId == filter.ReligiousTextTypeId);
            }


            return _result;
        }
        protected const string ContextString = "";
    }
}
