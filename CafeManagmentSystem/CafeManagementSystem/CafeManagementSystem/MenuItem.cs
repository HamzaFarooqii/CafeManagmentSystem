public class MenuItem
{
    public int ItemId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }

    // Additional properties such as category, availability, etc. can be added as needed

    public override string ToString()
    {
        return $"{Name} - ${Price}";
    }
}
