using System;
using System.Collections.Generic;
using System.Linq;

public class Address
{
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;

    public override string ToString() => $"{Street}, {City}, {PostalCode}, {Country}";
}

public class Product
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
    public string Category { get; set; } = string.Empty;

    public decimal CalculateTotal(int quantity) => Price * quantity;
}

public abstract class Delivery
{
    public Address Address { get; set; } = new Address();
    public DateTime EstimatedDeliveryDate { get; set; }
    public bool IsDelivered { get; protected set; }

    public abstract string GetDeliveryInfo();
    public abstract decimal CalculateCost();

    public virtual void MarkAsDelivered()
    {
        IsDelivered = true;
    }
}

public class HomeDelivery : Delivery
{
    public string CourierName { get; set; } = string.Empty;
    public string CourierCompany { get; set; } = string.Empty;
    public string RecipientPhone { get; set; } = string.Empty;
    public TimeSpan DeliveryTimeWindow { get; set; }

    public override string GetDeliveryInfo()
    {
        return $"Доставка на дом\n" +
               $"Адрес: {Address}\n" +
               $"Курьер: {CourierName} ({CourierCompany})\n" +
               $"Телефон: {RecipientPhone}\n" +
               $"Временное окно: {DeliveryTimeWindow}\n" +
               $"Ориентировочная дата: {EstimatedDeliveryDate:dd.MM.yyyy}";
    }

    public override decimal CalculateCost()
    {
        return 500m; 
    }
}

public class PickPointDelivery : Delivery
{
    public string PointName { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string PointId { get; set; } = string.Empty;
    public string StoragePeriod { get; set; } = "7 дней";
    public string OpeningHours { get; set; } = "09:00-21:00";

    public override string GetDeliveryInfo()
    {
        return $"Пункт выдачи\n" +
               $"Название: {PointName}\n" +
               $"Адрес: {Address}\n" +
               $"Компания: {Company}\n" +
               $"ID пункта: {PointId}\n" +
               $"Часы работы: {OpeningHours}\n" +
               $"Срок хранения: {StoragePeriod}\n" +
               $"Ориентировочная дата: {EstimatedDeliveryDate:dd.MM.yyyy}";
    }

    public override decimal CalculateCost()
    {
        return 300m; 
    }
}

public class ShopDelivery : Delivery
{
    public string ShopName { get; set; } = string.Empty;
    public string ShopCode { get; set; } = string.Empty;
    public string ManagerName { get; set; } = string.Empty;
    public string WorkingHours { get; set; } = "10:00-20:00";

    public override string GetDeliveryInfo()
    {
        return $"Самовывоз из магазина\n" +
               $"Магазин: {ShopName}\n" +
               $"Адрес: {Address}\n" +
               $"Код магазина: {ShopCode}\n" +
               $"Менеджер: {ManagerName}\n" +
               $"Часы работы: {WorkingHours}\n" +
               $"Ориентировочная дата: {EstimatedDeliveryDate:dd.MM.yyyy}";
    }

    public override decimal CalculateCost()
    {
        return 0m; 
    }
}

public interface IOrder
{
    int Number { get; }
    string Description { get; }
    DateTime OrderDate { get; }
    decimal TotalPrice { get; }
    void DisplayOrderInfo();
}

public abstract class Order<TDelivery> : IOrder where TDelivery : Delivery
{
    public TDelivery Delivery { get; set; } = default!;
    public int Number { get; set; }
    public string Description { get; set; } = string.Empty;
    public List<Product> Products { get; protected set; } = new List<Product>();
    public DateTime OrderDate { get; protected set; } = DateTime.Now;
    public OrderStatus Status { get; protected set; } = OrderStatus.Pending;

    public decimal TotalPrice => Products.Sum(p => p.Price);
    public decimal TotalCost => TotalPrice + Delivery.CalculateCost();

    int IOrder.Number => Number;
    string IOrder.Description => Description;
    DateTime IOrder.OrderDate => OrderDate;
    decimal IOrder.TotalPrice => TotalPrice;

    public void AddProduct(Product product)
    {
        Products.Add(product);
    }

    public void RemoveProduct(Product product)
    {
        Products.Remove(product);
    }

    public void DisplayAddress()
    {
        Console.WriteLine(Delivery.Address);
    }

    public virtual void DisplayOrderInfo()
    {
        Console.WriteLine($"Заказ #{Number}");
        Console.WriteLine($"Описание: {Description}");
        Console.WriteLine($"Дата заказа: {OrderDate:dd.MM.yyyy HH:mm}");
        Console.WriteLine($"Статус: {Status}");
        Console.WriteLine($"Товаров: {Products.Count}");
        Console.WriteLine($"Стоимость товаров: {TotalPrice:C}");
        Console.WriteLine($"Стоимость доставки: {Delivery.CalculateCost():C}");
        Console.WriteLine($"Общая стоимость: {TotalCost:C}");
        Console.WriteLine("Информация о доставке:");
        Console.WriteLine(Delivery.GetDeliveryInfo());
    }

    public void ChangeStatus(OrderStatus newStatus)
    {
        Status = newStatus;
        if (newStatus == OrderStatus.Delivered)
        {
            Delivery.MarkAsDelivered();
        }
    }

    public enum OrderStatus
    {
        Pending,
        Confirmed,
        Shipped,
        Delivered,
        Cancelled
    }
}

public class OnlineOrder<TDelivery> : Order<TDelivery> where TDelivery : Delivery
{
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;

    public override void DisplayOrderInfo()
    {
        base.DisplayOrderInfo();
        Console.WriteLine($"Клиент: {CustomerName}");
        Console.WriteLine($"Email: {CustomerEmail}");
        Console.WriteLine($"Телефон: {CustomerPhone}");
    }
}

public class OrderManager
{
    private List<IOrder> _orders = new List<IOrder>();

    public void AddOrder<TDelivery>(Order<TDelivery> order) where TDelivery : Delivery
    {
        _orders.Add(order);
    }

    public IEnumerable<Order<TDelivery>> GetOrders<TDelivery>() where TDelivery : Delivery
    {
        return _orders.OfType<Order<TDelivery>>();
    }

    public IEnumerable<IOrder> GetAllOrders()
    {
        return _orders;
    }

    public void ProcessAllOrders()
    {
        foreach (var order in _orders)
        {
            Console.WriteLine($"Заказ #{order.Number}: {order.Description}");
        }
    }

    public void PrintAllDeliveryInfo()
    {
        foreach (var order in _orders)
        {
            order.DisplayOrderInfo();
            Console.WriteLine(new string('-', 50));
        }
    }
}

class Program
{
    static void Main()
    {
        var orderManager = new OrderManager();

        var homeDelivery = new HomeDelivery
        {
            Address = new Address
            {
                Street = "ул. Северная, 123",
                City = "Краснодар",
                PostalCode = "123456",
                Country = "Россия"
            },
            EstimatedDeliveryDate = DateTime.Now.AddDays(2),
            CourierName = "Ева Константиновна",
            CourierCompany = "СДЭК",
            RecipientPhone = "+79611234567",
            DeliveryTimeWindow = TimeSpan.FromHours(3)
        };

        var homeOrder = new OnlineOrder<HomeDelivery>
        {
            Number = 1,
            Description = "Заказ электроники с доставкой на дом",
            Delivery = homeDelivery,
            CustomerName = "Лакиза Юля",
            CustomerEmail = "alex@example.com",
            CustomerPhone = "+79611234567"
        };

        homeOrder.AddProduct(new Product
        {
            Name = "Ноутбук",
            Price = 50000,
            Description = "Игровой ноутбук",
            Category = "Электроника"
        });

        homeOrder.AddProduct(new Product
        {
            Name = "Мышь",
            Price = 1500,
            Description = "Беспроводная мышь",
            Category = "Электроника"
        });

        orderManager.AddOrder(homeOrder);

        var pickPointDelivery = new PickPointDelivery
        {
            Address = new Address
            {
                Street = "пр. Мира, 45",
                City = "Краснодар",
                PostalCode = "123457",
                Country = "Россия"
            },
            EstimatedDeliveryDate = DateTime.Now.AddDays(3),
            PointName = "Пункт выдачи Boxberry",
            Company = "Boxberry",
            PointId = "BP12345"
        };

        var pickPointOrder = new OnlineOrder<PickPointDelivery>
        {
            Number = 2,
            Description = "Заказ в пункт выдачи",
            Delivery = pickPointDelivery,
            CustomerName = "Охмат Елена",
            CustomerEmail = "maria@example.com",
            CustomerPhone = "+79161234568"
        };

        pickPointOrder.AddProduct(new Product
        {
            Name = "Смартфон",
            Price = 30000,
            Description = "Флагманский смартфон",
            Category = "Электроника"
        });

        orderManager.AddOrder(pickPointOrder);

        var shopDelivery = new ShopDelivery
        {
            Address = new Address
            {
                Street = "ТЦ Галерея, 1 этаж",
                City = "Краснодар",
                PostalCode = "123458",
                Country = "Россия"
            },
            EstimatedDeliveryDate = DateTime.Now.AddDays(1),
            ShopName = "ТехноМир",
            ShopCode = "TM123",
            ManagerName = "Шевченко Константин"
        };

        var shopOrder = new OnlineOrder<ShopDelivery>
        {
            Number = 3,
            Description = "Заказ с самовывозом",
            Delivery = shopDelivery,
            CustomerName = "Охмат Елена",
            CustomerEmail = "dmitry@example.com",
            CustomerPhone = "+79161234569"
        };

        shopOrder.AddProduct(new Product
        {
            Name = "Наушники",
            Price = 5000,
            Description = "Беспроводные наушники",
            Category = "Электроника"
        });

        orderManager.AddOrder(shopOrder);

        Console.WriteLine("=== ИНФОРМАЦИЯ О ВСЕХ ЗАКАЗАХ ===\n");

        foreach (var order in orderManager.GetAllOrders())
        {
            order.DisplayOrderInfo();
            Console.WriteLine("\n" + new string('=', 60) + "\n");
        }

        Console.WriteLine("=== ИНФОРМАЦИЯ О ДОСТАВКЕ ===\n");
        orderManager.PrintAllDeliveryInfo();

        Console.WriteLine("=== ОБРАБОТКА ЗАКАЗОВ ===\n");
        orderManager.ProcessAllOrders();

        homeOrder.ChangeStatus(Order<HomeDelivery>.OrderStatus.Confirmed);
        Console.WriteLine($"\nСтатус заказа #{homeOrder.Number} изменен на: {homeOrder.Status}");

        Console.WriteLine("\n=== ЗАКАЗЫ С ДОСТАВКОЙ НА ДОМ ===");
        var homeOrders = orderManager.GetOrders<HomeDelivery>();
        foreach (var order in homeOrders)
        {
            Console.WriteLine($"Заказ #{order.Number} - {order.Description}");
        }

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}