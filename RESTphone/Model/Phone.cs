namespace RESTphone.Model
{
    public class Phone
    {
        public int Id { get; set; }
        public string? Model { get; set; }
        public int Price { get; set; }
        override public string ToString()
        {
            return $"Id: {Id}, Model: {Model}, Price: {Price}";
        }
    }
}
