DO $$  
BEGIN
    IF EXISTS (SELECT 1 FROM ecommerce.city) THEN
        RAISE NOTICE 'Geo Data already exists. Skipping seeding.';
        RETURN;
    END IF;

    CREATE TABLE ecommerce.temp_city (
        temp_id SERIAL PRIMARY KEY,
        name TEXT,
        plate_number INT,
        coordinates TEXT,
        districts_json JSONB
    );

    CREATE TABLE ecommerce.temp_district (
        temp_id SERIAL PRIMARY KEY,
        temp_city_id INT,
        name TEXT,
        coordinates TEXT,
        towns_json JSONB
    );

    CREATE TABLE ecommerce.temp_town (
        temp_id SERIAL PRIMARY KEY,
        temp_district_id INT,
        name TEXT,
        zip_code TEXT,
        neighborhoods_json JSONB
    );

    CREATE TABLE ecommerce.temp_neighborhood (
        temp_id SERIAL PRIMARY KEY,
        temp_town_id INT,
        name TEXT
    );

    INSERT INTO ecommerce.temp_city (name, plate_number, coordinates, districts_json)
    SELECT 
        (data ->> 'Province')::text,
        (data ->> 'PlateNumber')::int,
        (data ->> 'Coordinates')::text,
        data -> 'Districts'
    FROM ecommerce.temp_json;

    INSERT INTO ecommerce.temp_district (temp_city_id, name, coordinates, towns_json)
    SELECT 
        c.temp_id,
        (district_elem ->> 'District')::text,
        (district_elem ->> 'Coordinates')::text,
        district_elem -> 'Towns'
    FROM ecommerce.temp_city c
    CROSS JOIN jsonb_array_elements(c.districts_json) AS district_elem;

    INSERT INTO ecommerce.temp_town (temp_district_id, name, zip_code, neighborhoods_json)
    SELECT 
        d.temp_id,
        (town_elem ->> 'Town')::text,
        (town_elem ->> 'ZipCode')::text,
        town_elem -> 'Neighbourhoods'
    FROM ecommerce.temp_district d
    CROSS JOIN jsonb_array_elements(d.towns_json) AS town_elem;

    INSERT INTO ecommerce.temp_neighborhood (temp_town_id, name)
    SELECT 
        t.temp_id,
        neighborhood_elem::text
    FROM ecommerce.temp_town t
    CROSS JOIN jsonb_array_elements(t.neighborhoods_json) AS neighborhood_elem;

    INSERT INTO ecommerce.city (country_id, code, name, coordinates, status_id, is_deleted, created_by, create_date)
    SELECT 225, plate_number, name, coordinates, 1, 0, 1, now()
    FROM ecommerce.temp_city
    ON CONFLICT DO NOTHING;

    CREATE TABLE ecommerce.temp_cities_mapping AS
    SELECT tc.temp_id, c.city_id
    FROM ecommerce.temp_city tc
    JOIN ecommerce.city c ON c.name = tc.name AND c.code = tc.plate_number;

    INSERT INTO ecommerce.district (city_id, name, coordinates, status_id, is_deleted, created_by, create_date)
    SELECT 
        (SELECT city_id FROM ecommerce.temp_cities_mapping WHERE temp_id = td.temp_city_id),
        td.name,
        td.coordinates, 1, 0, 1, now()
    FROM ecommerce.temp_district td
    ON CONFLICT DO NOTHING;

    CREATE TABLE ecommerce.temp_districts_mapping AS
    SELECT td.temp_id, d.district_id
    FROM ecommerce.temp_district td
    JOIN ecommerce.district d ON d.name = td.name
    JOIN ecommerce.temp_cities_mapping tcm ON tcm.temp_id = td.temp_city_id
    JOIN ecommerce.city c ON c.city_id = tcm.city_id AND c.city_id = d.city_id;

    INSERT INTO ecommerce.town (district_id, name, zip_code, status_id, is_deleted, created_by, create_date)
    SELECT 
        (SELECT district_id FROM ecommerce.temp_districts_mapping WHERE temp_id = tt.temp_district_id),
        tt.name,
        tt.zip_code, 1, 0, 1, now()
    FROM ecommerce.temp_town tt
    ON CONFLICT DO NOTHING;

    CREATE TABLE ecommerce.temp_towns_mapping AS
    SELECT tt.temp_id, t.town_id
    FROM ecommerce.temp_town tt
    JOIN ecommerce.town t ON t.name = tt.name AND (t.zip_code = tt.zip_code OR (t.zip_code IS NULL AND tt.zip_code IS NULL))
    JOIN ecommerce.temp_districts_mapping tdm ON tdm.temp_id = tt.temp_district_id
    JOIN ecommerce.district d ON d.district_id = tdm.district_id AND d.district_id = t.district_id;

    INSERT INTO ecommerce.neighborhood (town_id, name, status_id, is_deleted, created_by, create_date)
    SELECT 
        (SELECT town_id FROM ecommerce.temp_towns_mapping WHERE temp_id = tn.temp_town_id),
        tn.name, 1, 0, 1, now()
    FROM ecommerce.temp_neighborhood tn
    ON CONFLICT DO NOTHING;

    --DROP TABLE temp_cities, temp_districts, temp_towns, temp_neighborhoods, temp_cities_mapping, temp_districts_mapping, temp_towns_mapping;

    RAISE NOTICE 'Geo Data seeding completed successfully.';
EXCEPTION
    WHEN OTHERS THEN
        RAISE EXCEPTION 'Geo Data tohumlama sırasında hata oluştu: %', SQLERRM;
END   $$;
