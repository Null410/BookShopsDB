--TBI
CREATE OR REPLACE FUNCTION before_worker_insert() 
RETURNS trigger AS $$
DECLARE role_ TEXT;
BEGIN
	role_ := (SELECT role FROM roles WHERE id = NEW.role_id);
	IF role_ = 'admin' OR NEW.login = 'admin'
	THEN
		--если он уже существует
		IF EXISTS (SELECT FROM workers WHERE role_id = NEW.role_id OR login = 'admin')
		THEN
			RAISE EXCEPTION 'Ошибка. Невозможно добавить более 1 администратора!';
		END IF;
		NEW.shop_id = null;
		NEW.login = 'admin';
		NEW.role_id = (SELECT id FROM roles WHERE role = 'admin');
	END IF;
return NEW;
END;
$$ LANGUAGE  plpgsql;

CREATE TRIGGER trigger_workers_insert
BEFORE INSERT ON workers FOR EACH ROW
EXECUTE PROCEDURE before_worker_insert ();

--TBU
CREATE OR REPLACE FUNCTION before_worker_update () 
RETURNS trigger AS $$
BEGIN
	IF OLD.login = 'admin'
	THEN
		IF OLD.login IS DISTINCT FROM NEW.login 
	  		OR OLD.role_id IS DISTINCT FROM NEW.role_id
			OR OLD.shop_id IS DISTINCT FROM NEW.shop_id
		THEN
			RAISE EXCEPTION 'Ошибка. Для администратора возможна только смена пароля!';
		END IF;
	ELSE
		IF NEW.login = 'admin'
			OR (SELECT role FROM roles WHERE id = NEW.role_id) = 'admin'
		THEN
			RAISE EXCEPTION 'Ошибка. Невозможно добавить администратора!';
		END IF;
	END IF;
return NEW;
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
	role_ := (SELECT role FROM roles WHERE id = OLD.role_id);
	IF (role_ = current_user)
	THEN
		RAISE EXCEPTION 'Ошибка. Невозможно удалить текущего пользователя!';
	END IF;
return OLD;
END;
$$ LANGUAGE  plpgsql;

CREATE TRIGGER trigger_workers_delete
BEFORE DELETE ON workers FOR EACH ROW
EXECUTE PROCEDURE check_worker_is_current ();