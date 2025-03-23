CREATE TABLE Product (
  product_id varchar(36) PRIMARY KEY default (gen_random_uuid()::TEXT),
  name TEXT NOT NULL,
  price REAL NOT NULL,
  description TEXT,
  image_url TEXT,
  estimated_prep_time INTEGER,  -- In minutes
);

CREATE TABLE CustomerOrder (
  order_id varchar(36) PRIMARY KEY default (gen_random_uuid()::TEXT),
  customer_id varchar(36),
  total_price REAL NOT NULL,
  discount_applied REAL DEFAULT 0,
  status TEXT CHECK(status IN ('pending', 'processing', 'completed', 'canceled')) NOT NULL,
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (customer_id) REFERENCES Customer(customer_id)
);

CREATE TABLE OrderDetail (
  order_detail_id varchar(36) PRIMARY KEY default (gen_random_uuid()::TEXT),
  order_id varchar(36) NOT NULL,
  product_id varchar(36) NOT NULL,
  quantity INTEGER NOT NULL,
  price REAL NOT NULL,
  FOREIGN KEY (order_id) REFERENCES CustomerOrder(order_id),
  FOREIGN KEY (product_id) REFERENCES Product(product_id)
);

CREATE TABLE Ingredient (
  ingredient_id varchar(36) PRIMARY KEY default (gen_random_uuid()::TEXT),
  name TEXT NOT NULL,
  unit TEXT NOT NULL,  -- e.g., grams, ml
  quantity REAL NOT NULL,
  warning_threshold REAL NOT NULL
);

CREATE TABLE Product_Ingredient (
  product_id varchar(36) NOT NULL,
  ingredient_id varchar(36) NOT NULL,
  quantity REAL NOT NULL,  -- Amount required (e.g., 200 ml of milk)
  PRIMARY KEY (product_id, ingredient_id),
  FOREIGN KEY (product_id) REFERENCES Product(product_id),
  FOREIGN KEY (ingredient_id) REFERENCES Ingredient(ingredient_id)
);
-- Matches UI
CREATE TABLE Voucher (
  voucher_id varchar(36) PRIMARY KEY default (gen_random_uuid()::TEXT),
  code TEXT UNIQUE NOT NULL,
  discount_amount REAL NOT NULL,
  is_single_use BOOLEAN NOT NULL,
  expiration_date DATE NOT NULL
);

CREATE TABLE Sales_Promotion (
  promo_id varchar(36) PRIMARY KEY default (gen_random_uuid()::TEXT),
  name TEXT NOT NULL,
  promotion_type TEXT CHECK (promotion_type in ('min_count', 'product')) NOT NULL,
  discount_amount REAL NOT NULL,
  min_order_amount REAL NOT NULL, -- used in promotion type: min_count
  valid_until DATE NOT NULL
);

CREATE TABLE Sales_Promotion_Product ( -- used in promotion type: product
    promo_id varchar(36) NOT NULL,
    product_id varchar(36) NOT NULL,
    PRIMARY KEY (promo_id, product_id),
    FOREIGN KEY (promo_id) REFERENCES Sales_Promotion(promo_id),
    FOREIGN KEY (product_id) REFERENCES Product(product_id)
);

-- Matches UI
CREATE TABLE Device (
  device_id varchar(36) PRIMARY KEY default(gen_random_uuid()::TEXT),
  name TEXT NOT NULL,
  device_state TEXT CHECK(state IN ('active', 'inactive')) NOT NULL,
  description TEXT,
);

CREATE TABLE Product_Device (
  product_id varchar(36) NOT NULL,
  device_id varchar(36) NOT NULL,
  PRIMARY KEY (product_id, device_id),
  FOREIGN KEY (product_id) REFERENCES Product(product_id),
  FOREIGN KEY (device_id) REFERENCES Device(device_id)
);

-- We can get revenue report by querying the invoice table
CREATE TABLE Invoice (
  invoice_id varchar(36) PRIMARY KEY default(gen_random_uuid()::TEXT),
  -- If expense is < 0, it is a revenue
  -- If expense is > 0, it is an expense 
  expense_amount REAL NOT NULL,
  invoice_state TEXT CHECK(state IN ('pending', 'paid', 'canceled')) NOT NULL,
  timestamp TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
); -- should add type of Invoice ???

CREATE TABLE Detail (
  detail_id varchar(36) PRIMARY KEY default(gen_random_uuid()::TEXT),
  label TEXT NOT NULL,
  description TEXT NOT NULL,
)

CREATE TABLE Invoice_Detail (
  invoice_id varchar(36) NOT NULL,
  detail_id varchar(36) NOT NULL,
  PRIMARY KEY (invoice_id, detail_id),
  FOREIGN KEY (invoice_id) REFERENCES Invoice(invoice_id),
  FOREIGN KEY (detail_id) REFERENCES Detail(detail_id)
);
CREATE TABLE Product_Sale (
  product_id varchar(36) NOT NULL,
  sale_timestamp TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
  quantity INTEGER NOT NULL,
  PRIMARY KEY (product_id, sale_timestamp),
  FOREIGN KEY (product_id) REFERENCES Product(product_id),
);


-- add later
/*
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