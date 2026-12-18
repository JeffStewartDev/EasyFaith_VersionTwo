

namespace EasyFaith_Bootstrap.Components.Model
{
    public class VwSimpleTextList : BaseModel
    {

        [BaseModelDataColumn(VwSimpleTextListColumnConstants.TextTypeId)]
        public int TextTypeId { get; set; }

        [BaseModelDataColumn(VwSimpleTextListColumnConstants.TextName)]
        public string TextName { get; set; } = string.Empty;

        [BaseModelDataColumn(VwSimpleTextListColumnConstants.CategoryId)]
        public int CategoryId { get; set; }

        [BaseModelDataColumn(VwSimpleTextListColumnConstants.CategoryName)]
        public string CategoryName { get; set; } = string.Empty;

        [BaseModelDataColumn(VwSimpleTextListColumnConstants.VersionId)]
        public int VersionId { get; set; }

        [BaseModelDataColumn(VwSimpleTextListColumnConstants.VersionName)]
        public string VersionName { get; set; } = string.Empty;

        [BaseModelDataColumn(VwSimpleTextListColumnConstants.LanguageId)]
        public int LanguageId { get; set; }

        [BaseModelDataColumn(VwSimpleTextListColumnConstants.LanguageName)]
        public string LanguageName { get; set; } = string.Empty;

        [BaseModelDataColumn(VwSimpleTextListColumnConstants.ChapterId)]
        public int ChapterId { get; set; }

        [BaseModelDataColumn(VwSimpleTextListColumnConstants.ChapterNumber)]
        public int ChapterNumber { get; set; }

        [BaseModelDataColumn(VwSimpleTextListColumnConstants.ChapterDescription)]
        public string ChapterDescription { get; set; } = string.Empty;

        [BaseModelDataColumn(VwSimpleTextListColumnConstants.ChapterTransliteration)]
        public string ChapterTransliteration { get; set; } = string.Empty;

        [BaseModelDataColumn(VwSimpleTextListColumnConstants.ChapterName)]
        public string ChapterName { get; set; } = string.Empty;

        [BaseModelDataColumn(VwSimpleTextListColumnConstants.ChapterTranslation)]
        public string ChapterTranslation { get; set; } = string.Empty;

        [BaseModelDataColumn(VwSimpleTextListColumnConstants.VerseCount)]
        public int VerseCount { get; set; }


        public override string GetSelectStatement() => @$"
SELECT
[{VwSimpleTextListColumnConstants.TextTypeId}],
[{VwSimpleTextListColumnConstants.TextName}],
[{VwSimpleTextListColumnConstants.CategoryId}],
[{VwSimpleTextListColumnConstants.CategoryName}],
[{VwSimpleTextListColumnConstants.VersionId}],
[{VwSimpleTextListColumnConstants.VersionName}],
[{VwSimpleTextListColumnConstants.LanguageId}],
[{VwSimpleTextListColumnConstants.LanguageName}],
[{VwSimpleTextListColumnConstants.ChapterId}],
[{VwSimpleTextListColumnConstants.ChapterNumber}],
[{VwSimpleTextListColumnConstants.ChapterDescription}],
[{VwSimpleTextListColumnConstants.ChapterTransliteration}],
[{VwSimpleTextListColumnConstants.ChapterName}],
[{VwSimpleTextListColumnConstants.ChapterTranslation}],
[{VwSimpleTextListColumnConstants.SortOrder}],
[{VwSimpleTextListColumnConstants.VerseCount}]
FROM [{VwSimpleTextListColumnConstants.TableName}]";

    }

    public class VwSimpleTextListColumnConstants
    {

        public const string TableName  = "vw_simple_text_list";

        public const string TextTypeId  = "Text_Type_Id";

        public const string TextName  = "Text_Name";

        public const string CategoryId  = "Category_Id";

        public const string CategoryName  = "Category_Name";

        public const string VersionId  = "Version_Id";

        public const string VersionName  = "Version_Name";

        public const string LanguageId  = "Language_Id";

        public const string LanguageName  = "Language_Name";
        
        public const string ChapterId = "Chapter_Id";

        public const string ChapterNumber  = "Chapter_Number";

        public const string ChapterDescription  = "Chapter_Description";

        public const string ChapterTransliteration  = "Chapter_Transliteration";

        public const string ChapterName  = "Chapter_Name";

        public const string ChapterTranslation  = "Chapter_Translation";

        public const string SortOrder  = "Sort_Order";        

        public const string VerseCount  = "Verse_Count";


    }
}
