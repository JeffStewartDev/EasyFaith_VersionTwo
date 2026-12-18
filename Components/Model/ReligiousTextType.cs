namespace EasyFaith_Bootstrap.Components.Model
{
    public class ReligiousTextType : BaseModel
    {
        [BaseModelDataColumn(ReligiousTextTypeColumnConstants.Id)]
        public int Id { get; set; }

        [BaseModelDataColumn(ReligiousTextTypeColumnConstants.Name)]
        public string Name { get; set; } = string.Empty;

        [BaseModelDataColumn(ReligiousTextTypeColumnConstants.Other)]
        public string Other { get; set; } = string.Empty;

        public override string GetSelectStatement() => @$"
SELECT
[{ReligiousTextTypeColumnConstants.Id}],
[{ReligiousTextTypeColumnConstants.Name}],
[{ReligiousTextTypeColumnConstants.Other}]
FROM [{ReligiousTextTypeColumnConstants.TableName}]";
    }

    public class ReligiousTextTypeColumnConstants
    {
        public const string TableName = "Religious_Text_Type";

        public const string Id = "Id";

        public const string Name = "Name";

        public const string Other = "Other";

    }
}
