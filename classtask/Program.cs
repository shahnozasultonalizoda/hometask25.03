using classtask;

Shop shop = new Shop();

Product product = new Phone()
{
    Id = 1,
    Name = "iPhone ",
    Price = 13000,
    Model = "13 pro max",
    Memory = 256
};

Product product1 = new Phone()
{
    Id = 2,
    Name = "Samsung ",
    Price = 15000,
    Model = " s26 ultra",
    Memory = 512
};

Product product2 = new Car()
{
    Id = 3,
    Name = "BMW ",
    Price = 1239000,
    Brand = "BMw M5",
    HorsePower = 717
};

Product product3 = new Car()
{
    Id = 4,
    Name = "Mercedes-Benz G-Class 2025",
    Price = 1539000,
    Brand = "Mercedes-Benz",
    HorsePower = 585
};




shop.AddProduct(product);
shop.AddProduct(product1);
shop.AddProduct(product2);
shop.AddProduct(product3);
shop.PrintProductList();
System.Console.WriteLine();
shop.RemoveProduct(product2);
shop.PrintProductList();

