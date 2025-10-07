using ConsoleApp1;
using ConsoleApp1.abstractFactory;
using ConsoleApp1.factory;
using ConsoleApp1.singleton;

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
