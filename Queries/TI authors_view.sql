--TRIGGER INSTEAD INSERT authors_view
CREATE OR REPLACE FUNCTION insert_authors_view () 
RETURNS trigger AS $$
DECLARE country_id_ integer;
BEGIN
	--проверка существования страны
	country_id_ := (SELECT id FROM countries WHERE country = NEW.country);
	IF country_id_ IS NULL
	THEN
		RAISE EXCEPTION 'Страна не найдена!';
	END;
	EXECUTE FORMAT('INSERT INTO authors(name, surname, 
				   patronymic,country_id, birthday, death) 
				   VALUES(''%I'',''%I'',''%I'',"%I","%I","%I")',
				   NEW.name, NEW.surname, NEW.patronymic, country_id, 
				   NEW.birhtday, NEW.death);
return NEW;
/*EXCEPTION
	WHEN others THEN
	RAISE EXCEPTION 'Ошибка. Что-то пошло не так!';
END;*/
END;
$$ LANGUAGE  plpgsql;

CREATE TRIGGER trigger_authors_view_insert
INSTEAD OF INSERT ON authors_view FOR EACH ROW
EXECUTE PROCEDURE insert_authors_view ();