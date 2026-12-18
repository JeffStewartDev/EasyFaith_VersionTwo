using System.Text;
using System.Xml.Linq;

namespace EasyFaith_Bootstrap.Components.Model
{
    public class SelectedToBeReadCollection
    {
        public ReligiousTextLanguage? SelectedReligiousTextLanguage { get; set; }
        public List<ReligiousTextBookChapterVerse> SelectedReligiousTextBookChapterVerses { get; set; } = [];
        public ReligiousTextBookChapter? SelectedReligiousTextBookChapter { get; set; }
        public ReligiousTextType? SelectedReligiousTextType { get; set; }
        public ReligiousTextCategory? SelectedReligiousTextCategory { get; set; }
        public ReligiousTextVersion? SelectedReligiousTextVersion { get; set; }
        public ReligiousTextBook? SelectedReligiousTextBook { get; set; }

        public override string ToString()
        {
            string? SelectedReligiousTextTypeName = SelectedReligiousTextType?.Name;
            string? SelectedReligiousTextLanguageName = SelectedReligiousTextLanguage?.Name;
            string? SelectedReligiousTextVersionName = SelectedReligiousTextVersion?.Name;
            string? SelectedReligiousTextCategoryName = SelectedReligiousTextCategory?.Name;
            string? SelectedReligiousTextBookName = SelectedReligiousTextBook?.Name;
            string? SelectedReligiousTextBookChapterName = SelectedReligiousTextBookChapter?.Name;
            SelectedReligiousTextBookChapterName = $"{SelectedReligiousTextBookChapterName}{(string.IsNullOrWhiteSpace(SelectedReligiousTextBookChapter?.Translation) ? string.Empty : $" ({SelectedReligiousTextBookChapter.Translation})")}" ;


            List<string> tmpProperties = [];

            StringBuilder sb = new();
            if (!string.IsNullOrWhiteSpace(SelectedReligiousTextTypeName) 
                && !tmpProperties.Any(x=>x == SelectedReligiousTextTypeName))
            {
                tmpProperties.Add(SelectedReligiousTextTypeName);
                sb.Append($"{SelectedReligiousTextTypeName} - ");
            }
            if (!string.IsNullOrWhiteSpace(SelectedReligiousTextLanguageName)
                && !tmpProperties.Any(x => x == SelectedReligiousTextLanguageName))
            {
                tmpProperties.Add(SelectedReligiousTextLanguageName);
                sb.Append($"{SelectedReligiousTextLanguageName} - ");
            }
            if (!string.IsNullOrWhiteSpace(SelectedReligiousTextVersionName)
                && !tmpProperties.Any(x => x == SelectedReligiousTextVersionName))
            {
                tmpProperties.Add(SelectedReligiousTextVersionName);
                sb.Append($"{SelectedReligiousTextVersionName} - ");
            }
            if (!string.IsNullOrWhiteSpace(SelectedReligiousTextCategoryName)
                && !tmpProperties.Any(x => x == SelectedReligiousTextCategoryName))
            {
                tmpProperties.Add(SelectedReligiousTextCategoryName);
                sb.Append($"{SelectedReligiousTextCategoryName} - ");
            }
            if (!string.IsNullOrWhiteSpace(SelectedReligiousTextBookName)
                && !tmpProperties.Any(x => x == SelectedReligiousTextBookName))
            {
                tmpProperties.Add(SelectedReligiousTextBookName);
                sb.Append($"{SelectedReligiousTextBookName} - ");
            }
            if (!string.IsNullOrWhiteSpace(SelectedReligiousTextBookChapterName)
                && !tmpProperties.Any(x => x == SelectedReligiousTextBookChapterName))
            {
                tmpProperties.Add(SelectedReligiousTextBookChapterName);
                sb.Append($"{SelectedReligiousTextBookChapterName} ");
            }



            return (string.IsNullOrWhiteSpace(sb.ToString()) ? base.ToString() : sb.ToString()) ?? string.Empty;
        }
    }
}
