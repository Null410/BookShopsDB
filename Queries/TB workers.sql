--TBI
CREATE OR REPLACE FUNCTION before_worker_insert() 
RETURNS trigger AS $$
DECLARE group_role_ TEXT;
BEGIN
	--проверка существования роли
	IF EXISTS(SELECT FROM pg_roles WHERE rolname = NEW.login)
	THEN
		RAISE EXCEPTION 'Ошибка. Пользователь уже существует!';
	END IF;
	--проверка добавления администратора
	group_role_ := (SELECT role FROM roles WHERE id = NEW.role_id);
	IF group_role_ IS NULL
	THEN
		RAISE EXCEPTION 'Ошибка. Роль не найдена!';
	END IF;
	--создание на основе выбранной роли
	IF group_role_ = 'admin'
	THEN
		NEW.shop_id = null;
		NEW.login = 'admin';
		--если он уже существует
		IF EXISTS (SELECT FROM pg_roles WHERE rolname = NEW.login)
		THEN
			RAISE EXCEPTION 'Ошибка. Администратор уже существует!';
		END IF;
		EXECUTE FORMAT('CREATE USER "%I" WITH CREATEROLE BYPASSRLS PASSWORD ''%I''',
					   NEW.login, NEW.password);
		EXECUTE FORMAT('GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES 
					   IN SCHEMA public TO "%I"', NEW.login);
		EXECUTE FORMAT('GRANT USAGE ON ALL SEQUENCES 
					   IN SCHEMA public TO "%I"', NEW.login);
	ELSE
		IF NEW.shop_id IS NULL
		THEN
			RAISE EXCEPTION 'Ошибка. Магазин не выбран!';
		END IF;
		--добавить пользователя и групповую роль
		EXECUTE FORMAT('CREATE USER "%I" PASSWORD ''%I'' CONNECTION LIMIT 1',
					   NEW.login, NEW.password);
		EXECUTE FORMAT('GRANT "%I" TO "%I"',
					   group_role_, NEW.login);
	END IF;
	NEW.password = md5(NEW.password);
return NEW;
/*EXCEPTION
	WHEN others THEN
	RAISE EXCEPTION 'Ошибка. Что-то пошло не так!';*/
END;
$$ LANGUAGE  plpgsql;

CREATE TRIGGER trigger_workers_insert
BEFORE INSERT ON workers FOR EACH ROW
EXECUTE PROCEDURE before_worker_insert ();

--TBU
CREATE OR REPLACE FUNCTION before_worker_update () 
RETURNS trigger AS $$
DECLARE group_role_ TEXT;
		old_group_role_ TEXT;
BEGIN
	IF OLD.login = 'admin'
	THEN
		IF OLD.login IS DISTINCT FROM NEW.login 
	  		OR OLD.role_id IS DISTINCT FROM NEW.role_id
			OR OLD.shop_id IS DISTINCT FROM NEW.shop_id
		THEN
			RAISE EXCEPTION 'Ошибка. Для администратора возможна только смена пароля!';
		END IF;
		NEW.shop_id = NULL; 
		--изменение пароля, если нужно
		IF OLD.password IS DISTINCT FROM NEW.password
		THEN
			EXECUTE FORMAT('ALTER ROLE "%I" WITH PASSWORD ''%I''',
						   OLD.login, NEW.password);
		END IF;
	ELSE
		IF NEW.shop_id IS NULL
		THEN
			RAISE EXCEPTION 'Ошибка. Магазин не выбран!';
		END IF;
		--проверка существования роли
		IF OLD.login IS DISTINCT FROM NEW.login
		THEN
			IF EXISTS(SELECT FROM pg_roles WHERE rolname = NEW.login)
			THEN
				RAISE EXCEPTION 'Ошибка. Пользователь уже существует!';
			END IF;
		END IF;
		--изменить role, если нужно
		IF OLD.role_id IS DISTINCT FROM NEW.role_id
		THEN
			group_role_ := (SELECT role FROM roles WHERE id = NEW.role_id);
			--если попытка изменить на админа
			IF group_role_ = 'admin'
			THEN
				RAISE EXCEPTION 'Ошибка. Невозможно добавить администратора!';
			END IF;
			old_group_role_ :=(SELECT role FROM roles WHERE id = OLD.role_id);
			--если роль не существует
			IF group_role_ IS NULL
			THEN
				RAISE EXCEPTION 'Ошибка. Роль не найдена!';
			END IF;
			--удалить прошлую
			EXECUTE FORMAT('REVOKE "%I" FROM "%I"',
						   old_group_role_, OLD.login);
			--добавить новую
			EXECUTE FORMAT('GRANT "%I" TO "%I"',
						   group_role_, OLD.login);
		END IF;
		--изменить пароль, если нужно
		IF OLD.password IS DISTINCT FROM md5(NEW.password)
		THEN
			EXECUTE FORMAT('ALTER ROLE "%I" WITH PASSWORD ''%I''',
						   OLD.login, NEW.password);
			NEW.password = md5(NEW.password);
		END IF;
		--изменить login, если нужно
		IF OLD.login IS DISTINCT FROM NEW.login
		THEN
			EXECUTE FORMAT('ALTER ROLE "%I" RENAME TO "%I"',
						   OLD.login, NEW.login);
		END IF;
	END IF;
return NEW;
/*EXCEPTION
	WHEN others THEN
	RAISE EXCEPTION 'Ошибка. Что-то пошло не так!';
*/
END;
$$ LANGUAGE  plpgsql;

CREATE TRIGGER trigger_workers_update
BEFORE UPDATE ON workers FOR EACH ROW
EXECUTE PROCEDURE before_worker_update ();

--TBD
CREATE OR REPLACE FUNCTION check_worker_is_current () 
RETURNS trigger AS $$
DECLARE role_ TEXT;
BEGIN
	IF (OLD.login = current_user)
	THEN
		RAISE EXCEPTION 'Ошибка. Невозможно удалить текущего пользователя!';
	END IF;
	--удаляем пользователя
	EXECUTE FORMAT('DROP USER "%I"', OLD.login);
return OLD;
/*EXCEPTION
	WHEN others THEN
	RAISE EXCEPTION 'Ошибка. Что-то пошло не так!';*/
END;
$$ LANGUAGE  plpgsql;

CREATE TRIGGER trigger_workers_delete
BEFORE DELETE ON workers FOR EACH ROW
EXECUTE PROCEDURE check_worker_is_current ();