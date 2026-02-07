

   public class Car
   {
        public int Id { get; set; }
        public string Name { get; set; }   
        public string Model { get; set; }  
        public string Number { get; set; } 
        public string BuyerName { get; set; } 
        public int Price { get; set; }
        public bool IsSold { get; set; } = false;

        public Car(int id, string name, string model, string number, string buyerName, int price)
        {
            Id = id;
            Name = name;
            Model = model;
            Number = number;
            BuyerName = buyerName;
            Price = price;
       
        }

}

