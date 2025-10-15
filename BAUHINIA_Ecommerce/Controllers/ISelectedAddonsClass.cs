namespace BAUHINIA_Ecommerce.Controllers
{
    public interface ISelectedAddonsClass
    {
        string Id { get; set; }
        string Value { get; set; }
    }

    public class SelectedAddonsClass : ISelectedAddonsClass
    {
        public string Id { get; set; }
        public string Value { get; set; }
    }
}