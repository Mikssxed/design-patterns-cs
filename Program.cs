using ConsoleApp1;

var builder = new InvoiceBuilder();
var invoice = builder.SetDate(DateTime.Now)
.SetInvoiceNumber("12345").SetVendor("Vendor Inc.").SetVendee("Vendee LLC").SetNote("This is a test invoice.")
.AddLineItem(new List<string>() { "Item 1", "Item 2" })
.Build();
