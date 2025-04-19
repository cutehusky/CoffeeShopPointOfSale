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