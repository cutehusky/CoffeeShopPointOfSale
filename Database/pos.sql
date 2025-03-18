
CREATE TABLE Customer (
  customer_id varchar(36) PRIMARY KEY default (gen_random_uuid()::TEXT),
  name TEXT NOT NULL
);

CREATE TABLE Category (
  category_id varchar(36) PRIMARY KEY default (gen_random_uuid()::TEXT),
  name TEXT NOT NULL
);

CREATE TABLE Product (
  product_id varchar(36) PRIMARY KEY default (gen_random_uuid()::TEXT),
  category_id varchar(36),
  name TEXT NOT NULL,
  price REAL NOT NULL,
  description TEXT,
  image_url TEXT,
  estimated_prep_time INTEGER,  -- In minutes
  FOREIGN KEY (category_id) REFERENCES Category(category_id)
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

CREATE TABLE Device (
  device_id varchar(36) PRIMARY KEY default(gen_random_uuid()::TEXT),
  name TEXT NOT NULL,
  bought_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
  manufacturer TEXT NOT NULL
);

CREATE TABLE Invoice (
  invoice_id varchar(36) PRIMARY KEY default(gen_random_uuid()::TEXT),
  expense_amount REAL NOT NULL,
  description TEXT NOT NULL
); -- should add type of Invoice ???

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