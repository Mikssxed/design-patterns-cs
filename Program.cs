using ConsoleApp1;
using ConsoleApp1.abstractFactory;
using ConsoleApp1.adapter;
using ConsoleApp1.chain;
using ConsoleApp1.decorator;
using ConsoleApp1.Facade;
using ConsoleApp1.factory;
using ConsoleApp1.Mediator;
using ConsoleApp1.Observer;
using ConsoleApp1.proxy;
using ConsoleApp1.singleton;
using ConsoleApp1.state;
using ConsoleApp1.strategy;
using ConsoleApp1.template;

var builder = new InvoiceBuilder();
var invoice = builder.SetDate(DateTime.Now)
.SetInvoiceNumber("12345").SetVendor("Vendor Inc.").SetVendee("Vendee LLC").SetNote("This is a test invoice.")
.AddLineItem(new List<string>() { "Item 1", "Item 2" })
.Build();

var shapeFactory = new ShapeFactory();

Shape shape1 = shapeFactory.CreateShape(ShapeType.Circle);
shape1.Render();

Shape shape2 = shapeFactory.CreateShape(ShapeType.Rectangle);
shape2.Render();

Shape shape3 = shapeFactory.CreateShape(ShapeType.Triangle);
shape3.Render();

var uiApplication = new Application(new WindowsFactory());
uiApplication.RenderUI();

var cfg = Configuration.GetInstance();

var strategy = new BikeStrategy();
var map = new Map(strategy);
var start = new Coordinate { Lat = 40.7128, Long = -74.0060 };
var end = new Coordinate { Lat = 34.0522, Long = -118.2437 };
map.CreateRoute(start, end);

var subscriber1 = new Subscriber("Subscriber 1");
var subscriber2 = new Subscriber("Subscriber 2");

var publisher = new Publisher();
publisher.Subscribe(subscriber1);
publisher.Subscribe(subscriber2);

publisher.Notify("New update available!");

publisher.Unsubscribe(subscriber1);
publisher.Notify("Another update available!");

var submitButton = new Button();
var clientType = new Checkbox();

new RegisterClientView(submitButton, clientType);

submitButton.Click();

clientType.Check();

var requestContext = new RequestContext()
{
    Request = new Request()
    {
        EntityId = 101,
        UserId = 14,
        UserRole = "User"
    },
    Response = new Response()
};

var resultHandler = new ResultHandler(null);
var validationHandler = new ValidationHandler(resultHandler);
var authorizationHandler = new AuthorizationHandler(validationHandler);
authorizationHandler.Handle(requestContext);
Console.WriteLine($"Success: {requestContext.Response.IsSuccess}, Message: {requestContext.Response.Message}");

var pdfGenerator = new PdfGenerator();
pdfGenerator.GenerateReport();

var excelGenerator = new ExcelGenerator();
excelGenerator.GenerateReport();

var csvGenerator = new CsvGenerator();
csvGenerator.GenerateReport();

var context = new Context();
context.EjectCard();
context.InsertCard();
context.InsertPin(1234);
context.InsertPin(888);
context.WithdrawCash(2000);
context.InsertCard();
context.InsertPin(888);
context.WithdrawCash(200);

INotificationSender notificationSender = new EmailSender();
notificationSender.SendNotification(1, new Notification { Title = "Test Email", Body = "This is a test email notification." });

var scanFacade = new ScanFacade();
scanFacade.Scan("wefwefw");

var pizzaBase = new LargePizza();
var cheesePizza = new CheesePizzaDecorator(pizzaBase);
cheesePizza.CalculatePrice();

var youtubeService = new ProxyYoutubeService();
youtubeService.GetVideo(123);