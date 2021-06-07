CREATE SEQUENCE serial_countries OWNED BY countries.id;

CREATE OR REPLACE FUNCTION before_countries_id () 
RETURNS trigger AS $$
BEGIN
	NEW.id = nextval('serial_countries');
	return NEW;
END;
$$ LANGUAGE  plpgsql;

CREATE TRIGGER trigger_countries_id
BEFORE INSERT ON countries FOR EACH ROW
EXECUTE PROCEDURE before_countries_id ();