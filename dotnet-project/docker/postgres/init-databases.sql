SELECT 'CREATE DATABASE sales_user_db'
WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'sales_user_db')\gexec

SELECT 'CREATE DATABASE sales_product_db'
WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'sales_product_db')\gexec

SELECT 'CREATE DATABASE sales_order_db'
WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'sales_order_db')\gexec
