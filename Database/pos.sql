CREATE TABLE Product (
  product_id varchar(36) PRIMARY KEY default (gen_random_uuid()::TEXT),
  category TEXT,
  name TEXT NOT NULL,
  price REAL NOT NULL,
  description TEXT,
  image_url TEXT,
  estimated_prep_time INTEGER  -- In minutes
); -- ok

CREATE TABLE CustomerOrder (
  order_id varchar(36) PRIMARY KEY default (gen_random_uuid()::TEXT),
  total_price REAL NOT NULL,
  discount_applied REAL DEFAULT 0,
  status TEXT CHECK(status IN ('pending', 'processing', 'completed', 'canceled')) NOT NULL,
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
  customer_name TEXT,
  customer_table TEXT
); -- ok

CREATE TABLE OrderDetail (
  no int,
  order_id varchar(36) NOT NULL,
  product_id varchar(36) NOT NULL,
  quantity INTEGER NOT NULL,
  price REAL NOT NULL,
  PRIMARY KEY (order_id, no),
  FOREIGN KEY (order_id) REFERENCES CustomerOrder(order_id),
  FOREIGN KEY (product_id) REFERENCES Product(product_id)
); -- ok

CREATE TABLE Ingredient (
  ingredient_id varchar(36) PRIMARY KEY default (gen_random_uuid()::TEXT),
  name TEXT NOT NULL,
  unit TEXT NOT NULL,  -- e.g., grams, ml
  quantity REAL NOT NULL,
  warning_threshold REAL NOT NULL
); -- ok

CREATE TABLE Product_Ingredient (
  product_id varchar(36) NOT NULL,
  ingredient_id varchar(36) NOT NULL,
  quantity REAL NOT NULL,  -- Amount required (e.g., 200 ml of milk)
  PRIMARY KEY (product_id, ingredient_id),
  FOREIGN KEY (product_id) REFERENCES Product(product_id),
  FOREIGN KEY (ingredient_id) REFERENCES Ingredient(ingredient_id)
); -- ok

CREATE TABLE Voucher (
  voucher_id varchar(36) PRIMARY KEY default (gen_random_uuid()::TEXT),
  code TEXT UNIQUE NOT NULL,
  discount_amount REAL NOT NULL,
  is_single_use BOOLEAN NOT NULL,
  expiration_date DATE NOT NULL
); -- ok

CREATE TABLE SalesPromotion (
  promo_id varchar(36) PRIMARY KEY default (gen_random_uuid()::TEXT),
  name TEXT NOT NULL,
  promotion_type TEXT CHECK (promotion_type in ('min_count', 'product')) NOT NULL,
  discount_amount REAL NOT NULL,
  min_order_amount REAL NOT NULL, -- used in promotion type: min_count
  valid_until DATE NOT NULL
); -- ok

CREATE TABLE SalesPromotion_Product ( -- used in promotion type: product
    promo_id varchar(36) NOT NULL,
    product_id varchar(36) NOT NULL,
    quantity INTEGER NOT NULL,  
    PRIMARY KEY (promo_id, product_id),
    FOREIGN KEY (promo_id) REFERENCES SalesPromotion(promo_id),
    FOREIGN KEY (product_id) REFERENCES Product(product_id)
); -- ok

CREATE TABLE Device (
  device_id varchar(36) PRIMARY KEY default(gen_random_uuid()::TEXT),
  name TEXT NOT NULL,
  device_state TEXT CHECK(device_state IN ('active', 'inactive')) NOT NULL,
  description TEXT
); -- ok

CREATE TABLE Product_Device (
  product_id varchar(36) NOT NULL,
  device_id varchar(36) NOT NULL,
  PRIMARY KEY (product_id, device_id),
  FOREIGN KEY (product_id) REFERENCES Product(product_id),
  FOREIGN KEY (device_id) REFERENCES Device(device_id)
); -- ok

CREATE TABLE Invoice (
  invoice_id varchar(36) PRIMARY KEY default(gen_random_uuid()::TEXT),
  expense_amount REAL NOT NULL,
  invoice_description TEXT,
  timestamp TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE Invoice_Detail (
  no int,  
  invoice_id varchar(36) NOT NULL,
  expense_amount REAL NOT NULL,
  ingredient_id varchar(36) default null,
  quantity REAL default 0,
  PRIMARY KEY (invoice_id, no),
  FOREIGN KEY (invoice_id) REFERENCES Invoice(invoice_id),
  FOREIGN KEY (ingredient_id) REFERENCES Ingredient(ingredient_id)
);

-- add later
/*

CREATE TABLE Product_Sale (
  product_id varchar(36) NOT NULL,
  sale_timestamp TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
  quantity INTEGER NOT NULL,
  PRIMARY KEY (product_id, sale_timestamp),
  FOREIGN KEY (product_id) REFERENCES Product(product_id)
);
CREATE TABLE Sales_Report (
  sales_report_id varchar(36) PRIMARY KEY default(gen_random_uuid()::TEXT),
  profit REAL NOT NULL,
  expenses REAL NOT NULL,
  sales_date DATE DEFAULT CURRENT_DATE NOT NULL
);

CREATE TABLE Product_Report (
  sales_report_id varchar(36) PRIMARY KEY default(gen_random_uuid()::TEXT), 
)
*/