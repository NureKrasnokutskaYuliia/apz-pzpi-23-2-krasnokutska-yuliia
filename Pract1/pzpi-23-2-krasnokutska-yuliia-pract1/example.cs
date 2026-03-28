public abstract class Report {
    public abstract void Generate();
}

public class CategoryReportHtml : Report {
    public override void Generate() =>
        Console.WriteLine("<html><body><h1>Звіт за категоріями</h1>...</body></html>");
}

public class CategoryReportJson : Report {
    public override void Generate() =>
        Console.WriteLine("{ \"title\": \"Category Report\", \"items\": [...] }");
}

public class CategoryReportPdf : Report {
    public override void Generate() =>
        Console.WriteLine("[PDF Content: Category Report with Tables and Charts]");
}

public class MonthlyReportHtml : Report {
    public override void Generate() =>
        Console.WriteLine("<html><body><h1>Місячний звіт</h1>...</body></html>");
}

public class MonthlyReportJson : Report {
    public override void Generate() =>
        Console.WriteLine("{ \"title\": \"Monthly Report\", \"data\": [...] }");
}

public class MonthlyReportPdf : Report {
    public override void Generate() =>
        Console.WriteLine("[PDF Content: Monthly Financial Summary]");
}

public interface IReportFormatter {
    void RenderHeader(string title);
    void RenderData(string content);
    void RenderFooter();
}

public class JsonFormatter : IReportFormatter {
    public void RenderHeader(string title) =>
        Console.WriteLine($"{{ \"title\": \"{title}\",");

    public void RenderData(string content) =>
        Console.WriteLine($"  \"data\": \"{content}\",");

    public void RenderFooter() =>
        Console.WriteLine("  \"status\": \"success\" }");
}

public class PdfFormatter : IReportFormatter {
    public void RenderHeader(string title) =>
        Console.WriteLine($"[PDF] --- {title} ---");

    public void RenderData(string content) =>
        Console.WriteLine($"[PDF] Body: {content}");

    public void RenderFooter() =>
        Console.WriteLine("[PDF] End of Document");
}

public class HtmlFormatter : IReportFormatter {
    public void RenderHeader(string title) =>
        Console.WriteLine($"<html><body><h1>{title}</h1>");

    public void RenderData(string content) =>
        Console.WriteLine($"  <p>{content}</p>");

    public void RenderFooter() =>
        Console.WriteLine("</body></html>");
}

public abstract class Report {
    protected IReportFormatter _formatter;

    protected Report(IReportFormatter formatter) => _formatter = formatter;

    public abstract void Generate();
}

public class CategoryReport : Report {
    public CategoryReport(IReportFormatter formatter) : base(formatter) { }

    public override void Generate() {
        _formatter.RenderHeader("Звіт за категоріями");

        _formatter.RenderData("Їжа: 1200 UAH, Транспорт: 400 UAH");

        _formatter.RenderFooter();
    }
}