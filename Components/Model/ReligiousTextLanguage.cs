using System.Text.Json.Serialization;

namespace EasyFaith_Bootstrap.Components.Model
{
    public class ReligiousTextLanguage : BaseModel
    {
        [BaseModelDataColumn(ReligiousTextLanguageColumnConstants.Id)]
        [JsonPropertyName(ReligiousTextLanguageColumnConstants.Id)]
        public int Id { get; set; }

        [BaseModelDataColumn(ReligiousTextLanguageColumnConstants.Name)]
        [JsonPropertyName(ReligiousTextLanguageColumnConstants.Name)]
        public string Name { get; set; } = string.Empty;

        [BaseModelDataColumn(ReligiousTextLanguageColumnConstants.Other)]
        [JsonPropertyName(ReligiousTextLanguageColumnConstants.Other)]
        public string Other { get; set; } = string.Empty;

        [BaseModelDataColumn(ReligiousTextLanguageColumnConstants.Code)]
        [JsonPropertyName(ReligiousTextLanguageColumnConstants.Code)]
        public string Code { get; set; } = string.Empty;

        public override string GetSelectStatement() =>@$"
SELECT
[{ReligiousTextLanguageColumnConstants.Id}],
[{ReligiousTextLanguageColumnConstants.Name}],
[{ReligiousTextLanguageColumnConstants.Other}],
[{ReligiousTextLanguageColumnConstants.Code}]
FROM [{ReligiousTextLanguageColumnConstants.TableName}]";
    }

    public class ReligiousTextLanguageColumnConstants
    {
        public const string TableName = "Religious_Text_Language";

        public const string Id = "Id";

        public const string Name = "Name";

        public const string Other = "Other";

        public const string Code = "code";


    }
}
