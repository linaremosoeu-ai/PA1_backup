namespace PA1
{
    public class Manufacturer
    {
        public string Name { get; set; }
        public string Country { get; set; }

        public Manufacturer() { }

        public Manufacturer(string name, string country)
        {
            Name = name;
            Country = country;
        }

        public string GetInfo()
        {
            return $"{Name} ({Country})";
        }

            
    }
}