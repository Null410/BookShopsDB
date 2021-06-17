--TRIGGER INSTEAD INSERT authors_view
CREATE OR REPLACE FUNCTION insert_authors_view () 
RETURNS trigger AS $$
DECLARE country_id_ integer;
BEGIN
	--проверка существования страны
	country_id_ := (SELECT id FROM countries WHERE country = NEW."Страна");
	IF country_id_ IS NULL
	THEN
		RAISE EXCEPTION 'Страна не найдена!';
	END IF;
	INSERT INTO authors(name, surname,patronymic,country_id, birthday, death) 
		VALUES(NEW."Имя", NEW."Фамилия", NEW."Отчество", country_id_,
				   NEW."Дата рождения", NEW."Дата смерти");
				  
RETURN NEW;
END;
$$ LANGUAGE  plpgsql;

CREATE TRIGGER trigger_authors_view_insert
INSTEAD OF INSERT ON authors_view FOR EACH ROW
EXECUTE PROCEDURE insert_authors_view ();

--TRIGGER INSTEAD UPDATE authors_view
CREATE OR REPLACE FUNCTION update_authors_view () 
RETURNS trigger AS $$
DECLARE country_id_ integer;
BEGIN
	--проверка существования страны
	country_id_ := (SELECT id FROM countries WHERE country = NEW."Страна");
	IF country_id_ IS NULL
	THEN
		RAISE EXCEPTION 'Страна не найдена!';
	END IF;
	UPDATE authors
	SET name = NEW."Имя",
	surname = NEW."Фамилия",
	patronymic = NEW."Отчество",
	country_id = country_id_,
  	birthday = NEW."Дата рождения",
 	death =  NEW."Дата смерти"
	WHERE id = OLD."Идентификатор";
RETURN NEW;
END;
$$ LANGUAGE  plpgsql;

CREATE TRIGGER trigger_authors_view_update
INSTEAD OF UPDATE ON authors_view FOR EACH ROW
EXECUTE PROCEDURE update_authors_view ();

--TRIGGER INSTEAD DELETE authors_view
CREATE OR REPLACE FUNCTION delete_authors_view () 
RETURNS trigger AS $$
BEGIN
	DELETE FROM authors WHERE id = OLD."Идентификатор";
RETURN OLD;
END;
$$ LANGUAGE  plpgsql;

CREATE TRIGGER trigger_authors_view_delete
INSTEAD OF DELETE ON authors_view FOR EACH ROW
EXECUTE PROCEDURE delete_authors_view ();
