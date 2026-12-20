using System.Text.Json.Serialization;

namespace EasyFaith_Bootstrap.Components.Model
{
    public class ReligiousTextBookChapterVerse : BaseModel
    {
        [BaseModelDataColumn(ReligiousTextBookChapterVerseColumnConstants.Id)]
        [JsonPropertyName(ReligiousTextBookChapterVerseColumnConstants.Id)]
        public int Id { get; set; }


        [BaseModelDataColumn(ReligiousTextBookChapterVerseColumnConstants.Number)]
        [JsonPropertyName(ReligiousTextBookChapterVerseColumnConstants.Number)]
        public int Number { get; set; }

        [BaseModelDataColumn(ReligiousTextBookChapterVerseColumnConstants.Text)]
        [JsonPropertyName(ReligiousTextBookChapterVerseColumnConstants.Text)]
        public string Text { get; set; } = string.Empty;

        [BaseModelDataColumn(ReligiousTextBookChapterVerseColumnConstants.RtbcId)]
        [JsonPropertyName(ReligiousTextBookChapterVerseColumnConstants.RtbcId)]
        public int RtbcId { get; set; }
        
        public override string GetSelectStatement() => @$"
SELECT
[{ReligiousTextBookChapterVerseColumnConstants.Id}],
[{ReligiousTextBookChapterVerseColumnConstants.Number}],
[{ReligiousTextBookChapterVerseColumnConstants.Text}],
[{ReligiousTextBookChapterVerseColumnConstants.RtbcId}]
FROM [{ReligiousTextBookChapterVerseColumnConstants.TableName}]";

    }

    public class ReligiousTextBookChapterVerseColumnConstants
    {
        public const string TableName = "Religious_Text_Book_Chapter_Verse";

        public const string Id = "Id";

        public const string Number = "Number";

        public const string Text = "text";

        public const string RtbcId = "RTBC_Id";


    }
}
