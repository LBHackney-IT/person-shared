namespace Hackney.Shared.Person.Domain
{
    public class AdditionalNeed
    {
        public AdditionalNeedItem Category { get; set; }
        public AdditionalNeedItem Attribute { get; set; }
        public AdditionalNeedItem AttributeValue { get; set; }
        public bool IsVisible { get; set; } = true;
    }

    public class AdditionalNeedItem
    {
        public string Code { get; set; }
        public string Value { get; set; }
    }
}
