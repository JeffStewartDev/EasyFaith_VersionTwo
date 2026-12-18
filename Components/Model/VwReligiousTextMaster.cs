

namespace EasyFaith_Bootstrap.Components.Model
{
    public class VwReligiousTextMaster : BaseModel
    {

        [BaseModelDataColumn(VwReligiousTextMasterColumnConstants.TextTypeId)]
        public int TextTypeId { get; set; }

        [BaseModelDataColumn(VwReligiousTextMasterColumnConstants.CategoryId)]
        public int CategoryId { get; set; }

        [BaseModelDataColumn(VwReligiousTextMasterColumnConstants.VersionId)]
        public int VersionId { get; set; }

        [BaseModelDataColumn(VwReligiousTextMasterColumnConstants.LanguageId)]
        public int LanguageId { get; set; }

        [BaseModelDataColumn(VwReligiousTextMasterColumnConstants.ChapterId)]
        public int ChapterId { get; set; }

        [BaseModelDataColumn(VwReligiousTextMasterColumnConstants.VerseId)]
        public int VerseId { get; set; }

        [BaseModelDataColumn(VwReligiousTextMasterColumnConstants.TypeName)]
        public string TypeName { get; set; } = string.Empty;

        [BaseModelDataColumn(VwReligiousTextMasterColumnConstants.CategoryName)]
        public string CategoryName { get; set; } = string.Empty;

        [BaseModelDataColumn(VwReligiousTextMasterColumnConstants.VersionName)]
        public string VersionName { get; set; } = string.Empty;

        [BaseModelDataColumn(VwReligiousTextMasterColumnConstants.VersionPath)]
        public string VersionPath { get; set; } = string.Empty;

        [BaseModelDataColumn(VwReligiousTextMasterColumnConstants.LanguageName)]
        public string LanguageName { get; set; } = string.Empty;

        [BaseModelDataColumn(VwReligiousTextMasterColumnConstants.ChapterMinimumName)]
        public string ChapterMinimumName { get; set; } = string.Empty;

        [BaseModelDataColumn(VwReligiousTextMasterColumnConstants.ChapterName)]
        public string ChapterName { get; set; } = string.Empty;

        [BaseModelDataColumn(VwReligiousTextMasterColumnConstants.ChapterTransliteration)]
        public string ChapterTransliteration { get; set; } = string.Empty;

        [BaseModelDataColumn(VwReligiousTextMasterColumnConstants.ChapterTranslation)]
        public string ChapterTranslation { get; set; } = string.Empty;

        [BaseModelDataColumn(VwReligiousTextMasterColumnConstants.ChapterType)]
        public string ChapterType { get; set; } = string.Empty;

        [BaseModelDataColumn(VwReligiousTextMasterColumnConstants.ChapterNumber)]
        public int ChapterNumber { get; set; }

        [BaseModelDataColumn(VwReligiousTextMasterColumnConstants.ChapterDescription)]
        public string ChapterDescription { get; set; } = string.Empty;

        [BaseModelDataColumn(VwReligiousTextMasterColumnConstants.VerseNumber)]
        public int VerseNumber { get; set; }

        [BaseModelDataColumn(VwReligiousTextMasterColumnConstants.VerseText)]
        public string VerseText { get; set; } = string.Empty;


        public override string GetSelectStatement() => @$"
SELECT
[{VwReligiousTextMasterColumnConstants.TextTypeId}],
[{VwReligiousTextMasterColumnConstants.CategoryId}],
[{VwReligiousTextMasterColumnConstants.VersionId}],
[{VwReligiousTextMasterColumnConstants.LanguageId}],
[{VwReligiousTextMasterColumnConstants.ChapterId}],
[{VwReligiousTextMasterColumnConstants.VerseId}],
[{VwReligiousTextMasterColumnConstants.TypeName}],
[{VwReligiousTextMasterColumnConstants.CategoryName}],
[{VwReligiousTextMasterColumnConstants.VersionName}],
[{VwReligiousTextMasterColumnConstants.VersionPath}],
[{VwReligiousTextMasterColumnConstants.LanguageName}],
[{VwReligiousTextMasterColumnConstants.ChapterMinimumName}],
[{VwReligiousTextMasterColumnConstants.ChapterName}],
[{VwReligiousTextMasterColumnConstants.ChapterTransliteration}],
[{VwReligiousTextMasterColumnConstants.ChapterTranslation}],
[{VwReligiousTextMasterColumnConstants.ChapterType}],
[{VwReligiousTextMasterColumnConstants.ChapterNumber}],
[{VwReligiousTextMasterColumnConstants.ChapterDescription}],
[{VwReligiousTextMasterColumnConstants.VerseNumber}],
[{VwReligiousTextMasterColumnConstants.VerseText}]
FROM [{VwReligiousTextMasterColumnConstants.TableName}]";

    }
    public class VwReligiousTextMasterColumnConstants
    {
        public const string TableName = "vw_Religious_Text_Master";

        public const string TextTypeId = "Text_Type_Id";

        public const string CategoryId = "Category_Id";

        public const string VersionId = "Version_Id";

        public const string LanguageId = "Language_Id";

        public const string ChapterId = "Chapter_Id";

        public const string VerseId = "Verse_Id";

        public const string TypeName  = "Type_Name";

        public const string CategoryName  = "Category_Name";

        public const string VersionName  = "Version_Name";

        public const string VersionPath  = "Version_Path";

        public const string LanguageName  = "Language_Name";

        public const string ChapterMinimumName  = "Chapter_Minimum_Name";

        public const string ChapterName  = "Chapter_Name";

        public const string ChapterTransliteration  = "Chapter_Transliteration";

        public const string ChapterTranslation  = "Chapter_Translation";

        public const string ChapterType  = "Chapter_Type";

        public const string ChapterNumber = "Chapter_Number";

        public const string ChapterDescription  = "Chapter_Description";

        public const string VerseNumber = "Verse_Number";

        public const string VerseText  = "Verse_Text";


    }
}
