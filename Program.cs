using ConsoleApp1;
using ConsoleApp1.abstractFactory;
using ConsoleApp1.factory;
using ConsoleApp1.Mediator;
using ConsoleApp1.Observer;
using ConsoleApp1.singleton;
using ConsoleApp1.strategy;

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
