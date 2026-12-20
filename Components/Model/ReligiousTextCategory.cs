using System.Text.Json.Serialization;

namespace EasyFaith_Bootstrap.Components.Model
{
    public class ReligiousTextCategory : BaseModel
    {
        [BaseModelDataColumn(ReligiousTextCategoryColumnConstants.Id)]
        [JsonPropertyName(ReligiousTextCategoryColumnConstants.Id)]
        public int Id { get; set; }

        [BaseModelDataColumn(ReligiousTextCategoryColumnConstants.Name)]
        [JsonPropertyName(ReligiousTextCategoryColumnConstants.Name)]
        public string Name { get; set; } = string.Empty;

        [BaseModelDataColumn(ReligiousTextCategoryColumnConstants.ReligiousTextTypeId)]
        [JsonPropertyName(ReligiousTextCategoryColumnConstants.ReligiousTextTypeId)]
        public int ReligiousTextTypeId { get; set; }

        public override string GetSelectStatement() => @$"
SELECT
[{ReligiousTextCategoryColumnConstants.Id}],
[{ReligiousTextCategoryColumnConstants.Name}],
[{ReligiousTextCategoryColumnConstants.ReligiousTextTypeId}]
FROM [{ReligiousTextCategoryColumnConstants.TableName}]";
    }

    public class ReligiousTextCategoryColumnConstants
    {
        public const string TableName = "Religious_Text_Category";

        public const string Id = "Id";

        public const string Name = "Name";

        public const string ReligiousTextTypeId = "Religious_Text_Type_Id";


    }
}
