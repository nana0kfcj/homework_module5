//singlton
public class ConfigurationManager
{
    // статическое поле для единственного экземпляра
    private static ConfigurationManager _instance;
    private static readonly object _lock = new object();

    // словарь для хранения настроек
    private Dictionary<string, string> _settings = new Dictionary<string, string>();

    //приватный конструктор
    private ConfigurationManager()
    {
        Console.WriteLine("[Система] экземпляр конфигурации создан.");
    }

    // статический метод получения объекта (Thread-safe)
    public static ConfigurationManager GetInstance()
    {
        if (_instance == null)
        {
            lock (_lock)
            {
                if (_instance == null)
                    _instance = new ConfigurationManager();
            }
        }
        return _instance;
    }

    // методы для работы с настройками
    public void SetSetting(string key, string value)
    {
        _settings[key] = value;
    }

    public string GetSetting(string key)
    {
        if (_settings.ContainsKey(key)) return _settings[key];
        return "настройка не найдена";
    }

    // простая загрузка из текстового файла (формат Ключ=значение)
    public void LoadFromFile(string path)
    {
        if (!File.Exists(path)) return;
        foreach (var line in File.ReadAllLines(path))
        {
            var parts = line.Split('=');
            if (parts.Length == 2) _settings[parts[0]] = parts[1];
        }
    }
}


//builder
// класс самого отчета
public class Report
{
    public string Header;
    public string Content;
    public string Footer;

    public void Display()
    {
        Console.WriteLine("--- ОТЧЕТ ---");
        Console.WriteLine(Header);
        Console.WriteLine(Content);
        Console.WriteLine(Footer);
        Console.WriteLine("-------------\n");
    }
}

// интерфейс строителя
public interface IReportBuilder
{
    void SetHeader(string header);
    void SetContent(string content);
    void SetFooter(string footer);
    Report GetReport();
}

// конкретный строитель для текста
public class TextReportBuilder : IReportBuilder
{
    private Report _report = new Report();
    public void SetHeader(string header) => _report.Header = "TITLE: " + header;
    public void SetContent(string content) => _report.Content = "TEXT: " + content;
    public void SetFooter(string footer) => _report.Footer = "SIGNATURE: " + footer;
    public Report GetReport() => _report;
}

// конкретный строитель для хтмл
public class HtmlReportBuilder : IReportBuilder
{
    private Report _report = new Report();
    public void SetHeader(string header) => _report.Header = "<h1>" + header + "</h1>";
    public void SetContent(string content) => _report.Content = "<p>" + content + "</p>";
    public void SetFooter(string footer) => _report.Footer = "<i>" + footer + "</i>";
    public Report GetReport() => _report;
}

// директор, который знает "рецепт" сборки
public class ReportDirector
{
    public void ConstructReport(IReportBuilder builder)
    {
        builder.SetHeader("ежемесячный отчет");
        builder.SetContent("все задачи выполнены успешно.");
        builder.SetFooter("Отдел разработки, 2026");
    }
}


//prototype


// товар
public class Product : ICloneable
{
    public string Name;
    public double Price;
    public object Clone() => new Product { Name = this.Name, Price = this.Price };
}

// заказ
public class Order : ICloneable
{
    public string PaymentMethod;
    public double ShippingCost;
    public List<Product> Products = new List<Product>();

    // глубокое клонирование
    public object Clone()
    {
        Order newOrder = new Order();
        newOrder.PaymentMethod = this.PaymentMethod;
        newOrder.ShippingCost = this.ShippingCost;

        // создаем новые объекты продуктов (важно11!!)
        foreach (var p in this.Products)
        {
            newOrder.Products.Add((Product)p.Clone());
        }
        return newOrder;
    }

    public void Show()
    {
        Console.WriteLine($"Заказ (Оплата: {PaymentMethod}, Доставка: {ShippingCost})");
        foreach (var p in Products) Console.WriteLine($"- {p.Name}: {p.Price}");
    }
}