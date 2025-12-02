
internal class Program
{
    private static void Main(string[] args)
    {
        ReportGenerate pdfReport = new ReportGenerate(new PDFReport());
        ReportGenerate excelReport = new ReportGenerate(new ExcelReport());

        var notify = new Notification(new EmailService());
        var notify2 = new Notification(new SmsService());
    }
}


//SOLID
/*
 * -- Single Responsibility Principle (SRP)
 * -- Open/Closed Principle (OCP)
 * -- Liskov Substitution Principle (LSP)
 * -- Interface Segregation Principle (ISP)
 * -- Dependency Inversion Principle (DIP)
 */

// Single Responsibility Principle (SRP)
class Invoice
{
    public void CalculateTotal()
    {
        // Logic to calculate total
    }
}
class InvoiceRepository
{
    public void SaveToDatabase()
    {
        // Logic to save invoice to database
    }
}

// Open / Closed Principle(OCP)
class ReportGenerator
{
    public void GenerateReport(string format)
    {
        if (format == "PDF")
        {
            // Generate PDF report
        }
        else if (format == "Excel")
        {
            // Generate Excel report
        }
    }
}

public interface IReport
{
    void generate();
}
class PDFReport : IReport
{
    public void generate()
    {
        // Generate PDF report
    }
}
class ExcelReport : IReport
{
    public void generate()
    {
        // Generate Excel report
    }
}

public class ReportGenerate
{
    public ReportGenerate(IReport report) => report.generate();
}


// Liskov Substitution Principle (LSP)

public abstract class Bird
{
    public abstract void Move();
}

public class Ostrich : Bird
{
    public override void Move()
    {
        Console.WriteLine("Running on land");
    }
}

public class Eagle : Bird
{
    public override void Move()
    {
        Console.WriteLine("Flying in the sky");
    }
}

// Interface Segregation Principle (ISP)

public interface Iprinter
{
    void Print();
}
public interface IScanner
{
    void Scan();
}
public class AllInOnePrinter : Iprinter, IScanner
{
    public void Print()
    {
        // Print logic
    }
    public void Scan()
    {
        // Scan logic
    }
}

// Dependency Inversion Principle (DIP)

public interface IMessageService
{
     void Send(string message);
}
public class EmailService : IMessageService
{
    public void Send(string message)
    {
        // Send email logic
    }
}
public class SmsService : IMessageService
{
    public void Send(string message)
    {
        // Send email logic
    }
}

public class Notification
{
    private readonly IMessageService _messageService;
    public Notification(IMessageService messageService)
    {
        _messageService = messageService;
    }
    public void Notify(string message)
    {
        _messageService.Send(message);
    }
}
