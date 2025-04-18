using Backend.Models.DTOMapping;
using Mscc.GenerativeAI;
using DTO;
using Microsoft.EntityFrameworkCore;
using Model = Mscc.GenerativeAI.Model;

namespace Backend.Services.Application;

public class LLmSearch: EntityFrameworkService
{
    private readonly GoogleAI _googleAI;
    private readonly  GenerativeModel _model;
    
    public LLmSearch(AppDbContext appDbContext) : base(appDbContext)
    {
        _googleAI = new GoogleAI(apiKey: "");
        _model = _googleAI.GenerativeModel(model: Model.Gemini15Flash);
    }
    
    // TODO: load prompt from file
    public static readonly string TableStruct = """
                                         create table "Devices"
                                         (
                                             "DeviceId"     uuid                     not null
                                                 constraint "PK_Devices"
                                                     primary key,
                                             "Name"         text                     not null,
                                             "DeviceStatus" integer                  not null,
                                             "Description"  text,
                                             "CreatedAt"    timestamp with time zone not null,
                                             "UpdatedAt"    timestamp with time zone not null
                                         );
                                         
                                         alter table "Devices"
                                             owner to postgres;
                                         
                                         create table "Ingredients"
                                         (
                                             "IngredientId"     uuid                     not null
                                                 constraint "PK_Ingredients"
                                                     primary key,
                                             "Name"             text                     not null,
                                             "Unit"             text                     not null,
                                             "Quantity"         real                     not null,
                                             "WarningThreshold" real                     not null,
                                             "CreatedAt"        timestamp with time zone not null,
                                             "UpdatedAt"        timestamp with time zone not null
                                         );
                                         
                                         alter table "Ingredients"
                                             owner to postgres;
                                         
                                         create table "Invoices"
                                         (
                                             "InvoiceId"          uuid                     not null
                                                 constraint "PK_Invoices"
                                                     primary key,
                                             "ExpenseAmount"      real                     not null,
                                             "InvoiceDescription" text,
                                             "Timestamp"          timestamp with time zone not null,
                                             "CreatedAt"          timestamp with time zone not null,
                                             "UpdatedAt"          timestamp with time zone not null,
                                             "Name"               text default ''::text    not null
                                         );
                                         
                                         alter table "Invoices"
                                             owner to postgres;
                                         
                                         create table "Products"
                                         (
                                             "ProductId"         uuid                     not null
                                                 constraint "PK_Products"
                                                     primary key,
                                             "Category"          text,
                                             "Name"              text                     not null,
                                             "Price"             real                     not null,
                                             "Description"       text,
                                             "ImageUrl"          text,
                                             "EstimatedPrepTime" integer                  not null,
                                             "CreatedAt"         timestamp with time zone not null,
                                             "UpdatedAt"         timestamp with time zone not null
                                         );
                                         
                                         alter table "Products"
                                             owner to postgres;
                                         
                                         create table "SalesPromotions"
                                         (
                                             "PromoId"         uuid                     not null
                                                 constraint "PK_SalesPromotions"
                                                     primary key,
                                             "Name"            text                     not null,
                                             "PromotionType"   integer                  not null,
                                             "DiscountAmount"  real                     not null,
                                             "DiscountPercent" real                     not null,
                                             "MinOrderAmount"  real                     not null,
                                             "StartDate"       timestamp with time zone not null,
                                             "ValidUntil"      timestamp with time zone not null,
                                             "CreatedAt"       timestamp with time zone not null,
                                             "UpdatedAt"       timestamp with time zone not null
                                         );
                                         
                                         alter table "SalesPromotions"
                                             owner to postgres;
                                         
                                         create table "Vouchers"
                                         (
                                             "VoucherId"       uuid                     not null
                                                 constraint "PK_Vouchers"
                                                     primary key,
                                             "Code"            text                     not null,
                                             "DiscountAmount"  real                     not null,
                                             "DiscountPercent" real                     not null,
                                             "MaxUseCount"     integer                  not null,
                                             "UsedCount"       integer                  not null,
                                             "IsUnlimited"     boolean                  not null,
                                             "StartDate"       timestamp with time zone not null,
                                             "ExpirationDate"  timestamp with time zone not null,
                                             "CreatedAt"       timestamp with time zone not null,
                                             "UpdatedAt"       timestamp with time zone not null
                                         );
                                         
                                         alter table "Vouchers"
                                             owner to postgres;
                                         
                                         create table "Orders"
                                         (
                                             "OrderId"          uuid                     not null
                                                 constraint "PK_Orders"
                                                     primary key,
                                             "TotalPrice"       real                     not null,
                                             "DiscountApplied"  real                     not null,
                                             "Tax"              real                     not null,
                                             "ServiceCharge"    real                     not null,
                                             "Status"           integer                  not null,
                                             "CreatedAt"        timestamp with time zone not null,
                                             "UpdatedAt"        timestamp with time zone not null,
                                             "CustomerName"     text,
                                             "CustomerTable"    text,
                                             "AppliedVoucherId" uuid
                                                 constraint "FK_Orders_Vouchers_AppliedVoucherId"
                                                     references "Vouchers"
                                                     on delete set null
                                         );
                                         
                                         alter table "Orders"
                                             owner to postgres;
                                         
                                         create index "IX_Orders_AppliedVoucherId"
                                             on "Orders" ("AppliedVoucherId");
                                         
                                         create unique index "IX_Vouchers_Code"
                                             on "Vouchers" ("Code");
                                         
                                         create table "InvoiceDetails"
                                         (
                                             "InvoiceId"     uuid           not null
                                                 constraint "FK_InvoiceDetails_Invoices_InvoiceId"
                                                     references "Invoices"
                                                     on delete cascade,
                                             "No"            integer        not null,
                                             "Name"          text           not null,
                                             "ExpenseAmount" real           not null,
                                             "Quantity"      real           not null,
                                             "IngredientId"  uuid
                                                 constraint "FK_InvoiceDetails_Ingredients_IngredientId"
                                                     references "Ingredients",
                                             "Tax"           real default 0 not null,
                                             constraint "PK_InvoiceDetails"
                                                 primary key ("InvoiceId", "No")
                                         );
                                         
                                         alter table "InvoiceDetails"
                                             owner to postgres;
                                         
                                         create index "IX_InvoiceDetails_IngredientId"
                                             on "InvoiceDetails" ("IngredientId");
                                         
                                         create table "OrderDetails"
                                         (
                                             "OrderId"   uuid    not null
                                                 constraint "FK_OrderDetails_Orders_OrderId"
                                                     references "Orders"
                                                     on delete cascade,
                                             "No"        integer not null,
                                             "Quantity"  integer not null,
                                             "Price"     real    not null,
                                             "ProductId" uuid
                                                 constraint "FK_OrderDetails_Products_ProductId"
                                                     references "Products"
                                                     on delete set null,
                                             constraint "PK_OrderDetails"
                                                 primary key ("OrderId", "No")
                                         );
                                         
                                         alter table "OrderDetails"
                                             owner to postgres;
                                         
                                         create index "IX_OrderDetails_ProductId"
                                             on "OrderDetails" ("ProductId");
                                         
                                         create table "Product_Device"
                                         (
                                             "ProductId" uuid not null
                                                 constraint "FK_Product_Device_Products_ProductId"
                                                     references "Products"
                                                     on delete cascade,
                                             "DeviceId"  uuid not null
                                                 constraint "FK_Product_Device_Devices_DeviceId"
                                                     references "Devices"
                                                     on delete cascade,
                                             constraint "PK_Product_Device"
                                                 primary key ("ProductId", "DeviceId")
                                         );
                                         
                                         alter table "Product_Device"
                                             owner to postgres;
                                         
                                         create index "IX_Product_Device_DeviceId"
                                             on "Product_Device" ("DeviceId");
                                         
                                         create table "Product_Ingredient"
                                         (
                                             "ProductId"    uuid not null
                                                 constraint "FK_Product_Ingredient_Products_ProductId"
                                                     references "Products"
                                                     on delete cascade,
                                             "IngredientId" uuid not null
                                                 constraint "FK_Product_Ingredient_Ingredients_IngredientId"
                                                     references "Ingredients"
                                                     on delete cascade,
                                             "Quantity"     real not null,
                                             constraint "PK_Product_Ingredient"
                                                 primary key ("ProductId", "IngredientId")
                                         );
                                         
                                         alter table "Product_Ingredient"
                                             owner to postgres;
                                         
                                         create index "IX_Product_Ingredient_IngredientId"
                                             on "Product_Ingredient" ("IngredientId");
                                         
                                         create table "SalesPromotion_Product"
                                         (
                                             "PromoId"   uuid    not null
                                                 constraint "FK_SalesPromotion_Product_SalesPromotions_PromoId"
                                                     references "SalesPromotions"
                                                     on delete cascade,
                                             "ProductId" uuid    not null
                                                 constraint "FK_SalesPromotion_Product_Products_ProductId"
                                                     references "Products"
                                                     on delete cascade,
                                             "Quantity"  integer not null,
                                             constraint "PK_SalesPromotion_Product"
                                                 primary key ("PromoId", "ProductId")
                                         );
                                         
                                         alter table "SalesPromotion_Product"
                                             owner to postgres;
                                         
                                         create index "IX_SalesPromotion_Product_ProductId"
                                             on "SalesPromotion_Product" ("ProductId");
                                         """; 
    
    public static string ConstraintCommon { get; set; } = $"""
                                         use case-sensitive table name and column name. 
                                         use "" for table name and column name.
                                         Don't end with ;
                                         sql query must be used for PostgreSQL.
                                         don't use markdown output.
                                         don't output in format ```sql ```
                                         output sql query string only without any explanation.
                                         """;
    public static string PromptOrder { get; set; } = $"""
                                         Here are database tables:
                                         {TableStruct}
                                         Generate SQL query for PostgreSQL to find orders with the following details: 
                                         """;
    public static string ConstraintOrder { get; set; } = $"""
                                         The SQL query must be valid and return a list of orders. 
                                         The SQL query must be in the format of:
                                         SELECT * FROM "Orders" WHERE ... base on description.
                                         {ConstraintCommon}
                                         """;
    
    public static string PromptProduct { get; set; } = $"""
                                         Here are database tables:
                                         {TableStruct}
                                         Generate SQL query for PostgreSQL to find products with the following details: 
                                         """;

    public static string ConstraintProduct { get; set; } = $"""
                                                            The SQL query must be valid and return a list of product. 
                                                            The SQL query must be in the format of:
                                                            SELECT * FROM "Products" WHERE ... base on description.
                                                            {ConstraintCommon}
                                                            """;
    public static string PromptIngredient { get; set; } = $"""
                                         Here are database tables:
                                         {TableStruct}
                                         Generate SQL query for PostgreSQL to find ingredients with the following details: 
                                         """;
    
    public static string ConstraintIngredient { get; set; } = $"""
                                            The SQL query must be valid and return a list of ingredients. 
                                            The SQL query must be in the format of:
                                            SELECT * FROM "Ingredients" WHERE ... base on description.
                                            {ConstraintCommon}
                                            """;
    public static string PromptDevice { get; set; } = $"""
                                         Here are database tables:
                                         {TableStruct}
                                         Generate SQL query for PostgreSQL to find devices with the following details: 
                                         """;
    
    public static string ConstraintDevice { get; set; } = $"""
                                            The SQL query must be valid and return a list of devices. 
                                            The SQL query must be in the format of:
                                            SELECT * FROM "Devices" WHERE ... base on description.
                                            {ConstraintCommon}
                                            """;
    
    public static string PromptInvoice { get; set; } = $"""
                                         Here are database tables:
                                         {TableStruct}
                                         Generate SQL query for PostgreSQL to find invoices with the following details: 
                                         """;
    
    public static string ConstraintInvoice { get; set; } = $"""
                                            The SQL query must be valid and return a list of invoices. 
                                            The SQL query must be in the format of:
                                            SELECT * FROM "Invoices" WHERE ... base on description.
                                            {ConstraintCommon}
                                            """;
    
    public async Task<List<OrderDTO>> SearchOrder(string prompt)
    {
        var query = PromptOrder + prompt + ConstraintOrder;
        var response = await _model.GenerateContent(query);
        Console.WriteLine(response.Text);
        var sql = response.Text;
        if (string.IsNullOrEmpty(sql))
        {
            throw new InvalidOperationException("Can not generate SQL query");
        }
        var orders = await AppDbContext.Orders
            .FromSqlRaw(sql)
            .Include(o => o.AppliedVoucher)
            .Include(o => o.OrderDetails)
            .ThenInclude(od => od.Product)
            .Select(o => new OrderDTOMapper().ConvertTo(o))
            .ToListAsync();
        return orders;
    }
    
    public async Task<List<ProductDTO>> SearchProduct(string prompt)
    {
        var query = PromptProduct + prompt + ConstraintProduct;
        var response = await _model.GenerateContent(query);
        Console.WriteLine(response.Text);
        var sql = response.Text;
        if (string.IsNullOrEmpty(sql))
        {
            throw new InvalidOperationException("Can not generate SQL query");
        }
        var products = await AppDbContext.Products
            .FromSqlRaw(sql)
            .Include(p => p.ProductIngredients)
            .ThenInclude(pi => pi.Ingredient)
            .Include(p => p.ProductDevices)
            .ThenInclude(pd => pd.Device)
            .Select(p => new ProductDTOMapper().ConvertTo(p))
            .ToListAsync();
        return products;
    }
    
    public async Task<List<IngredientDTO>> SearchIngredient(string prompt)
    {
        var query = PromptIngredient + prompt + ConstraintIngredient;
        var response = await _model.GenerateContent(query);
        Console.WriteLine(response.Text);
        var sql = response.Text;
        if (string.IsNullOrEmpty(sql))
        {
            throw new InvalidOperationException("Can not generate SQL query");
        }
        var ingredients = await AppDbContext.Ingredients
            .FromSqlRaw(sql)
            .Select(i => new IngredientDTOMapper().ConvertTo(i))
            .ToListAsync();
        return ingredients;
    }
    
    public async Task<List<DeviceDTO>> SearchDevice(string prompt)
    {
        var query = PromptDevice + prompt + ConstraintDevice;
        var response = await _model.GenerateContent(query);
        Console.WriteLine(response.Text);
        var sql = response.Text;
        if (string.IsNullOrEmpty(sql))
        {
            throw new InvalidOperationException("Can not generate SQL query");
        }
        var devices = await AppDbContext.Devices
            .FromSqlRaw(sql)
            .Select(d => new DeviceDTOMapper().ConvertTo(d))
            .ToListAsync();
        return devices;
    }
    
    public async Task<List<InvoiceDTO>> SearchInvoice(string prompt)
    {
        var query = PromptInvoice + prompt + ConstraintInvoice;
        var response = await _model.GenerateContent(query);
        Console.WriteLine(response.Text);
        var sql = response.Text;
        if (string.IsNullOrEmpty(sql))
        {
            throw new InvalidOperationException("Can not generate SQL query");
        }
        var invoices = await AppDbContext.Invoices
            .FromSqlRaw(sql)
            .Include(invoice => invoice.InvoiceDetail)
            .ThenInclude(detail => detail.Ingredient)
            .Select(i => new InvoiceDTOMapper().ConvertTo(i))
            .ToListAsync();
        return invoices;
    }
    
    public class ChartData
    {
        public string Label { get; set; }
        public float Value { get; set; }
    }
    
    public static string PromptChart { get; set; } = $"""
                                         Here are database tables:
                                         {TableStruct}
                                         Generate SQL query for PostgreSQL to get data to draw chart (pair of label and value) with the following details: 
                                         """;
    
    public static string ConstraintChart { get; set; } = $"""
                                            The SQL query must be valid and return a list of chart data. 
                                            The SQL query must be in the format of:
                                            SELECT xxx as "Label", xxx as "Value" FROM ... WHERE ... base on description.
                                            {ConstraintCommon}
                                            """;

    public async Task<List<ChartData>> BuildChartData(string prompt)
    {
        var query = PromptChart + prompt + ConstraintChart;
        var response = _model.GenerateContent(query).Result;
        Console.WriteLine(response.Text);
        var sql = response.Text;
        if (string.IsNullOrEmpty(sql))
        {
            throw new InvalidOperationException("Can not generate SQL query");
        }

        var chartData = await AppDbContext.Set<ChartData>()
            .FromSqlRaw(sql)
            .ToListAsync();
        return chartData;
    }
}