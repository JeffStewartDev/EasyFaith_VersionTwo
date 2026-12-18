namespace EasyFaith_Bootstrap.Components.Model
{
    public abstract class BaseModel
    {

        public abstract string GetSelectStatement();
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class BaseModelDataColumn : Attribute
    {
        public BaseModelDataColumn() { }
        public BaseModelDataColumn(string name) { Name = name; }
        public string Name { get; set; } = string.Empty;
    }
}
