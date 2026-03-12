-- Schéma de démonstration pour le SQL Agent

CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    username VARCHAR(50) UNIQUE NOT NULL,
    email VARCHAR(100) UNIQUE NOT NULL,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE products (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    description TEXT,
    price DECIMAL(10, 2) NOT NULL,
    stock_quantity INTEGER NOT NULL,
    category VARCHAR(50)
);

CREATE TABLE orders (
    id SERIAL PRIMARY KEY,
    user_id INTEGER REFERENCES users(id),
    order_date TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    total_amount DECIMAL(10, 2) NOT NULL,
    status VARCHAR(20) DEFAULT 'Pending'
);

CREATE TABLE order_items (
    id SERIAL PRIMARY KEY,
    order_id INTEGER REFERENCES orders(id),
    product_id INTEGER REFERENCES products(id),
    quantity INTEGER NOT NULL,
    unit_price DECIMAL(10, 2) NOT NULL
);

-- Insertion de données de test
INSERT INTO users (username, email) VALUES 
('alice', 'alice@example.com'),
('bob', 'bob@example.com'),
('charlie', 'charlie@example.com');

INSERT INTO products (name, description, price, stock_quantity, category) VALUES 
('Laptop Pro', 'High performance laptop', 1200.00, 10, 'Electronics'),
('Wireless Mouse', 'Ergonomic wireless mouse', 25.00, 50, 'Electronics'),
('Coffee Maker', 'Automatic coffee maker', 80.00, 15, 'Appliances'),
('Desk Lamp', 'LED desk lamp', 35.00, 20, 'Furniture');

INSERT INTO orders (user_id, total_amount, status) VALUES 
(1, 1225.00, 'Shipped'),
(2, 80.00, 'Processing');

INSERT INTO order_items (order_id, product_id, quantity, unit_price) VALUES 
(1, 1, 1, 1200.00),
(1, 2, 1, 25.00),
(2, 3, 1, 80.00);