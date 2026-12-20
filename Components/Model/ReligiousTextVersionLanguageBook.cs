using System.Text.Json.Serialization;

namespace EasyFaith_Bootstrap.Components.Model
{
    public class ReligiousTextVersionLanguageBook : BaseModel
    {
        [BaseModelDataColumn(ReligiousTextVersionLanguageBookColumnConstants.Id)]
        [JsonPropertyName(ReligiousTextVersionLanguageBookColumnConstants.Id)]
        public int Id { get; set; }

        [BaseModelDataColumn(ReligiousTextVersionLanguageBookColumnConstants.ReligiousTextLanguageId)]
        [JsonPropertyName(ReligiousTextVersionLanguageBookColumnConstants.ReligiousTextLanguageId)]
        public int ReligiousTextLanguageId { get; set; }

        [BaseModelDataColumn(ReligiousTextVersionLanguageBookColumnConstants.ReligiousTextVersionId)]
        [JsonPropertyName(ReligiousTextVersionLanguageBookColumnConstants.ReligiousTextVersionId)]
        public int ReligiousTextVersionId { get; set; }

        [BaseModelDataColumn(ReligiousTextVersionLanguageBookColumnConstants.BookId)]
        [JsonPropertyName(ReligiousTextVersionLanguageBookColumnConstants.BookId)]
        public int BookId { get; set; }


        public override string GetSelectStatement() => @$"
SELECT
[{ReligiousTextVersionLanguageBookColumnConstants.Id}],
[{ReligiousTextVersionLanguageBookColumnConstants.ReligiousTextLanguageId}],
[{ReligiousTextVersionLanguageBookColumnConstants.ReligiousTextVersionId}],
[{ReligiousTextVersionLanguageBookColumnConstants.BookId}]
FROM [{ReligiousTextVersionLanguageBookColumnConstants.TableName}]";

    }

    public class ReligiousTextVersionLanguageBookColumnConstants
    {
        public const string TableName = "Religious_Text_Version_Language_Book";

        public const string Id = "Id";

        public const string ReligiousTextLanguageId = "Religious_Text_Language_Id";

        public const string ReligiousTextVersionId = "Religious_Text_Version_Id";

        public const string BookId = "Book_Id";

    }
}
