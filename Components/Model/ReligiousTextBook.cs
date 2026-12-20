using System.Text.Json.Serialization;

namespace EasyFaith_Bootstrap.Components.Model
{
    public class ReligiousTextBook : BaseModel
    {
        [BaseModelDataColumn(ReligiousTextBookColumnConstants.Id)]
        [JsonPropertyName(ReligiousTextBookColumnConstants.Id)]
        public int Id { get; set; }

        [BaseModelDataColumn(ReligiousTextBookColumnConstants.Name)]
        [JsonPropertyName(ReligiousTextBookColumnConstants.Name)]
        public string Name { get; set; } = string.Empty;

        [BaseModelDataColumn(ReligiousTextBookColumnConstants.ChapterCount)]
        [JsonPropertyName(ReligiousTextBookColumnConstants.ChapterCount)]
        public int ChapterCount { get; set; }

        [BaseModelDataColumn(ReligiousTextBookColumnConstants.VerseCount)]
        [JsonPropertyName(ReligiousTextBookColumnConstants.VerseCount)]
        public int VerseCount { get; set; }

        [BaseModelDataColumn(ReligiousTextBookColumnConstants.SortOrder)]
        [JsonPropertyName(ReligiousTextBookColumnConstants.SortOrder)]
        public int SortOrder { get; set; }

        [BaseModelDataColumn(ReligiousTextBookColumnConstants.Description)]
        [JsonPropertyName(ReligiousTextBookColumnConstants.Description)]
        public string Description { get; set; } = string.Empty;

        public override string GetSelectStatement() => @$"
SELECT
[{ReligiousTextBookColumnConstants.Id}],
[{ReligiousTextBookColumnConstants.Name}],
[{ReligiousTextBookColumnConstants.ChapterCount}],
[{ReligiousTextBookColumnConstants.VerseCount}],
[{ReligiousTextBookColumnConstants.SortOrder}],
[{ReligiousTextBookColumnConstants.Description}]
FROM [{ReligiousTextBookColumnConstants.TableName}]";
    }

    public class ReligiousTextBookColumnConstants
    {

        public const string TableName = "Religious_Text_Book";

        public const string Id = "Id";

        public const string Name = "Name";

        public const string ChapterCount = "Chapter_Count";

        public const string VerseCount = "Verse_Count";

        public const string SortOrder = "Sort_Order";

        public const string Description = "description";

    }
}
