-- ranGO! - Estrutura do banco de dados (PostgreSQL 14+ / Supabase)
-- Executar em um banco vazio. Gerado a partir do modelo do Entity Framework e alinhado ao banco de produção.

CREATE EXTENSION IF NOT EXISTS pgcrypto;

CREATE TABLE restaurants (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    name character varying(255) NOT NULL,
    created_at timestamp without time zone NOT NULL DEFAULT now(),
    CONSTRAINT restaurants_pkey PRIMARY KEY (id)
);

CREATE TABLE users (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    restaurant_id uuid NOT NULL,
    fullname character varying(255) NOT NULL,
    email character varying(255) NOT NULL,
    password_hash character varying(255) NOT NULL,
    role character varying(80) NOT NULL,
    CONSTRAINT users_pkey PRIMARY KEY (id),
    CONSTRAINT users_restaurant_id_fkey FOREIGN KEY (restaurant_id) REFERENCES restaurants (id),
    CONSTRAINT users_role_check CHECK (role IN ('WAITER', 'STOCKER', 'ADMIN')),
    CONSTRAINT users_restaurant_email_key UNIQUE (restaurant_id, email)
);

CREATE TABLE addresses (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    cep char(8) NOT NULL,
    name character varying(255) NOT NULL,
    neighboorhood character varying(255) NOT NULL,
    city character varying(100) NOT NULL,
    country character varying(80) NOT NULL DEFAULT 'BR',
    complement character varying(255),
    number character varying(5) NOT NULL,
    CONSTRAINT addresses_pkey PRIMARY KEY (id)
);

CREATE TABLE products (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    gtin character varying(14),
    restaurant_id uuid NOT NULL,
    name character varying(255) NOT NULL,
    description text,
    price numeric(10,2) NOT NULL,
    measure character varying(3) NOT NULL,
    validity date NOT NULL,
    total numeric(10,2),
    is_deleted boolean NOT NULL DEFAULT false,
    created_at timestamp without time zone NOT NULL DEFAULT now(),
    updated_at timestamp without time zone NOT NULL DEFAULT now(),
    CONSTRAINT products_pkey PRIMARY KEY (id),
    CONSTRAINT products_restaurant_id_fkey FOREIGN KEY (restaurant_id) REFERENCES restaurants (id)
);

CREATE TABLE products_limits (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    product_id uuid NOT NULL,
    min_limit numeric(10,2) NOT NULL,
    max_limit numeric(10,2) NOT NULL,
    context character varying(255) NOT NULL,
    CONSTRAINT products_limits_pkey PRIMARY KEY (id),
    CONSTRAINT products_limits_product_id_fkey FOREIGN KEY (product_id) REFERENCES products (id),
    CONSTRAINT products_limits_context_check CHECK (context IN ('WEEKEDAYS', 'WEEKENDS', 'EVENTS'))
);

CREATE TABLE suppliers (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    cnpj char(14) NOT NULL,
    email character varying(255) NOT NULL,
    legal_name character varying(255) NOT NULL,
    display_name character varying(255) NOT NULL,
    phone_number character varying(13) NOT NULL,
    deadline integer NOT NULL,
    restaurant_id uuid NOT NULL,
    status character varying(20) NOT NULL DEFAULT 'AVAILABLE',
    is_deleted boolean NOT NULL DEFAULT false,
    CONSTRAINT suppliers_pkey PRIMARY KEY (id),
    CONSTRAINT suppliers_restaurant_id_fkey FOREIGN KEY (restaurant_id) REFERENCES restaurants (id),
    CONSTRAINT suppliers_restaurant_cnpj_key UNIQUE (restaurant_id, cnpj)
);

CREATE TABLE supplier_addresses (
    supplier_id uuid NOT NULL,
    address_id uuid NOT NULL,
    CONSTRAINT supplier_addresses_pkey PRIMARY KEY (supplier_id, address_id),
    CONSTRAINT supplier_addresses_supplier_id_fkey FOREIGN KEY (supplier_id) REFERENCES suppliers (id),
    CONSTRAINT supplier_addresses_address_id_fkey FOREIGN KEY (address_id) REFERENCES addresses (id)
);

CREATE TABLE suppliers_products (
    supplier_id uuid NOT NULL,
    product_id uuid NOT NULL,
    CONSTRAINT suppliers_products_pkey PRIMARY KEY (supplier_id, product_id),
    CONSTRAINT suppliers_products_supplier_id_fkey FOREIGN KEY (supplier_id) REFERENCES suppliers (id),
    CONSTRAINT suppliers_products_product_id_fkey FOREIGN KEY (product_id) REFERENCES products (id)
);

CREATE TABLE menus (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    name character varying(255),
    restaurant_id uuid NOT NULL,
    CONSTRAINT menus_pkey PRIMARY KEY (id),
    CONSTRAINT menus_restaurant_id_fkey FOREIGN KEY (restaurant_id) REFERENCES restaurants (id),
    CONSTRAINT menus_restaurant_id_key UNIQUE (restaurant_id)
);

CREATE TABLE categories (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    name character varying(255) NOT NULL,
    created_at timestamp without time zone NOT NULL DEFAULT now(),
    CONSTRAINT categories_pkey PRIMARY KEY (id)
);

CREATE TABLE dishes (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    menu_id uuid NOT NULL,
    name character varying(255) NOT NULL,
    photo_url character varying(80),
    price numeric(10,2) NOT NULL,
    category_id uuid NOT NULL,
    is_available boolean NOT NULL DEFAULT true,
    is_deleted boolean NOT NULL DEFAULT false,
    created_at timestamp without time zone NOT NULL DEFAULT now(),
    updated_at timestamp without time zone,
    description text,
    CONSTRAINT dishes_pkey PRIMARY KEY (id),
    CONSTRAINT dishes_menu_id_fkey FOREIGN KEY (menu_id) REFERENCES menus (id),
    CONSTRAINT dishes_category_id_fkey FOREIGN KEY (category_id) REFERENCES categories (id)
);

CREATE TABLE dish_products (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    dish_id uuid NOT NULL,
    product_id uuid NOT NULL,
    quantity numeric(10,2) NOT NULL,
    measure character varying(255) NOT NULL,
    CONSTRAINT dish_products_pkey PRIMARY KEY (id),
    CONSTRAINT dish_products_dish_id_fkey FOREIGN KEY (dish_id) REFERENCES dishes (id),
    CONSTRAINT dish_products_product_id_fkey FOREIGN KEY (product_id) REFERENCES products (id)
);

CREATE TABLE orders (
    id uuid NOT NULL DEFAULT gen_random_uuid(),
    table_number character varying(3) NOT NULL,
    user_id uuid NOT NULL,
    details text NOT NULL DEFAULT '',
    total numeric(10,2) NOT NULL,
    status character varying(255) NOT NULL DEFAULT 'NEW',
    is_deleted boolean NOT NULL DEFAULT false,
    CONSTRAINT orders_pkey PRIMARY KEY (id),
    CONSTRAINT orders_user_id_fkey FOREIGN KEY (user_id) REFERENCES users (id),
    CONSTRAINT orders_status_check CHECK (status IN ('NEW', 'PREPARING', 'IN_ATTENDEMENT', 'CLOSED'))
);

CREATE TABLE orders_dishes (
    order_id uuid NOT NULL,
    dish_id uuid NOT NULL,
    CONSTRAINT orders_dishes_pkey PRIMARY KEY (order_id, dish_id),
    CONSTRAINT orders_dishes_order_id_fkey FOREIGN KEY (order_id) REFERENCES orders (id),
    CONSTRAINT orders_dishes_dish_id_fkey FOREIGN KEY (dish_id) REFERENCES dishes (id)
);

CREATE INDEX idx_users_restaurant_id ON users (restaurant_id);
CREATE INDEX idx_products_restaurant_id ON products (restaurant_id);
CREATE INDEX idx_products_limits_product_id ON products_limits (product_id);
CREATE INDEX idx_suppliers_restaurant_id ON suppliers (restaurant_id);
CREATE INDEX idx_dishes_menu_id ON dishes (menu_id);
CREATE INDEX idx_dish_products_dish_id ON dish_products (dish_id);
CREATE INDEX idx_orders_user_id ON orders (user_id);
CREATE INDEX idx_orders_dishes_dish_id ON orders_dishes (dish_id);
