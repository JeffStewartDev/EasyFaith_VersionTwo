using System.Text.Json.Serialization;

namespace EasyFaith_Bootstrap.Components.Model
{
    public class ReligiousTextBookChapter : BaseModel
    {
        [BaseModelDataColumn(ReligiousTextBookChapterColumnConstants.Id)]
        [JsonPropertyName(ReligiousTextBookChapterColumnConstants.Id)]
        public int Id { get; set; }

        [BaseModelDataColumn(ReligiousTextBookChapterColumnConstants.Name)]
        [JsonPropertyName(ReligiousTextBookChapterColumnConstants.Name)]
        public string Name { get; set; } = string.Empty;

        [BaseModelDataColumn(ReligiousTextBookChapterColumnConstants.Transliteration)]
        [JsonPropertyName(ReligiousTextBookChapterColumnConstants.Transliteration)]
        public string Transliteration { get; set; } = string.Empty;

        [BaseModelDataColumn(ReligiousTextBookChapterColumnConstants.Translation)]
        [JsonPropertyName(ReligiousTextBookChapterColumnConstants.Translation)]
        public string Translation { get; set; } = string.Empty;

        [BaseModelDataColumn(ReligiousTextBookChapterColumnConstants.Type)]
        [JsonPropertyName(ReligiousTextBookChapterColumnConstants.Type)]
        public string Type { get; set; } = string.Empty;

        [BaseModelDataColumn(ReligiousTextBookChapterColumnConstants.TotalVerses)]
        [JsonPropertyName(ReligiousTextBookChapterColumnConstants.TotalVerses)]
        public int TotalVerses { get; set; }

        [BaseModelDataColumn(ReligiousTextBookChapterColumnConstants.RtvlbId)]
        [JsonPropertyName(ReligiousTextBookChapterColumnConstants.RtvlbId)]
        public int RtvlbId { get; set; }

        [BaseModelDataColumn(ReligiousTextBookChapterColumnConstants.Number)]
        [JsonPropertyName(ReligiousTextBookChapterColumnConstants.Number)]
        public int Number { get; set; }

        [BaseModelDataColumn(ReligiousTextBookChapterColumnConstants.Description)]
        [JsonPropertyName(ReligiousTextBookChapterColumnConstants.Description)]
        public string Description { get; set; } = string.Empty;

        public override string GetSelectStatement() => @$"
SELECT
[{ReligiousTextBookChapterColumnConstants.Id}],
[{ReligiousTextBookChapterColumnConstants.Name}],
[{ReligiousTextBookChapterColumnConstants.Transliteration}],
[{ReligiousTextBookChapterColumnConstants.Translation}],
[{ReligiousTextBookChapterColumnConstants.Type}],
[{ReligiousTextBookChapterColumnConstants.TotalVerses}],
[{ReligiousTextBookChapterColumnConstants.RtvlbId}],
[{ReligiousTextBookChapterColumnConstants.Number}],
[{ReligiousTextBookChapterColumnConstants.Description}]
FROM [{ReligiousTextBookChapterColumnConstants.TableName}]";

    }

    public class ReligiousTextBookChapterColumnConstants
    {
        public const string TableName = "Religious_Text_Book_Chapter";

        public const string Id = "id";

        public const string Name = "name";

        public const string Transliteration = "transliteration";

        public const string Translation = "translation";

        public const string Type = "type";

        public const string TotalVerses = "total_verses";

        public const string RtvlbId = "RTVLB_Id";

        public const string Number = "Number";

        public const string Description = "Description";


    }
}
