-- ranGO! - Restaurante e usuário de demonstração
-- Executar depois do schema.sql. A senha é gravada com BCrypt (pgcrypto), o mesmo formato validado pelo app.
-- Login: admin@rango.demo / rango123  (troque a senha antes de usar em produção)

WITH restaurant AS (
    INSERT INTO restaurants (name) VALUES ('Restaurante Demonstração')
    RETURNING id
)
INSERT INTO users (restaurant_id, fullname, email, password_hash, role)
SELECT id, 'Administrador Demo', 'admin@rango.demo', crypt('rango123', gen_salt('bf')), 'ADMIN'
FROM restaurant;
