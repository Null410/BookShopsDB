--DROP POLICY shop_books ON shop_books;
--DROP POLICY workers_policy ON workers;
--ALTER TABLE publish_books DISABLE ROW LEVEL SECURITY;

/*CREATE USER admin WITH CREATEROLE BYPASSRLS PASSWORD 'admin';
GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA public TO admin;
GRANT USAGE ON ALL SEQUENCES IN SCHEMA public TO admin;*/
INSERT INTO workers(login, password, role_id) 
VALUES ('admin', 'admin', (SELECT id FROM roles WHERE role = 'admin'));

/*CREATE ROLE seller;*/
GRANT SELECT ON ALL TABLES IN SCHEMA public TO seller;
GRANT INSERT, UPDATE, DELETE ON shop_books TO seller;
GRANT USAGE ON SEQUENCE serial_shop_books TO seller;

/*CREATE ROLE librarian;*/
GRANT SELECT ON ALL TABLES IN SCHEMA public TO librarian;
GRANT INSERT, UPDATE, DELETE ON publish_books TO librarian;
GRANT USAGE ON SEQUENCE serial_publish_books TO librarian;
GRANT INSERT, UPDATE, DELETE ON books TO librarian;
GRANT USAGE ON SEQUENCE serial_books TO librarian;

--REVOKE ALL PRIVILEGES ON shops FROM seller, librarian;  нельзя
REVOKE ALL PRIVILEGES ON used_districts, shop_books_view,
	shops_without_workers, district_shops_all_and_types_count,
	publishes_from_shops_cities
FROM seller, librarian;
--shops_workers - удалено

ALTER TABLE workers ENABLE ROW LEVEL SECURITY;
CREATE POLICY workers_policy ON workers
FOR SELECT
TO PUBLIC
USING (current_user = login);

ALTER TABLE shop_books ENABLE ROW LEVEL SECURITY;
CREATE POLICY shop_books_seller_policy ON shop_books
FOR ALL
TO seller
USING (shop_id = (SELECT shop_id FROM workers WHERE login = current_user));

CREATE POLICY shop_books_librarian_policy ON shop_books
FOR SELECT
TO librarian
USING (shop_id = (SELECT shop_id FROM workers WHERE login = current_user));

/*CREATE USER seller1 PASSWORD '' CONNECTION LIMIT 1;
GRANT seller TO seller1;

--INSERT INTO workers(login, password, role, shop_id) 
--VALUES ('seller1', '', (SELECT id FROM roles WHERE role = 'seller'), 7);

CREATE USER librarian1 PASSWORD '' CONNECTION LIMIT 1;
GRANT librarian TO librarian1;

--INSERT INTO workers(login, password, role, shop_id) 
--VALUES ('librarian1', '', (SELECT id FROM roles WHERE role = librarian'), 7);*/