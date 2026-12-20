using System.Text.Json.Serialization;

namespace EasyFaith_Bootstrap.Components.Model
{
    public class ReligiousTextVersion : BaseModel
    {
        [BaseModelDataColumn(ReligiousTextVersionColumnConstants.Id)]
        [JsonPropertyName(ReligiousTextVersionColumnConstants.Id)]
        public int Id { get; set; }

        [BaseModelDataColumn(ReligiousTextVersionColumnConstants.Name)]
        [JsonPropertyName(ReligiousTextVersionColumnConstants.Name)]
        public string Name { get; set; } = string.Empty;

        [BaseModelDataColumn(ReligiousTextVersionColumnConstants.Other)]
        [JsonPropertyName(ReligiousTextVersionColumnConstants.Other)]
        public string Other { get; set; } = string.Empty;

        [BaseModelDataColumn(ReligiousTextVersionColumnConstants.ReligiousTextCategoryId)]
        [JsonPropertyName(ReligiousTextVersionColumnConstants.ReligiousTextCategoryId)]
        public int ReligiousTextCategoryId { get; set; }

        public override string GetSelectStatement() => @$"
SELECT
[{ReligiousTextVersionColumnConstants.Id}],
[{ReligiousTextVersionColumnConstants.Name}],
[{ReligiousTextVersionColumnConstants.Other}],
[{ReligiousTextVersionColumnConstants.ReligiousTextCategoryId}]
FROM [{ReligiousTextVersionColumnConstants.TableName}]";
    }

    public class ReligiousTextVersionColumnConstants
    {
        public const string TableName = "Religious_Text_Version";

        public const string Id = "Id";

        public const string Name = "Name";

        public const string Other = "Other";

        public const string ReligiousTextCategoryId = "Religious_Text_Category_Id";


    }
}
