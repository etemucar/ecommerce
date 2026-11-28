-- geo_data_seeder.sql
-- Bu script, C# kodu tarafından doldurulacak JSON verisini ayrıştırır.

DO $$
DECLARE
    -- JSON içeriği, C# kodu tarafından $json_content$ tag'leri arasına yerleştirilecektir.
    json_data JSONB := $json_content${json_placeholder}$json_content$;
    city_rec RECORD;
    district_rec RECORD;
    town_rec RECORD;
    current_city_id INT;
    current_district_id INT;
BEGIN
    -- KRİTİK KONTROL: Eğer Cities tablosu boş değilse, tohumlamayı atla (Idempotens)
    IF EXISTS (SELECT 1 FROM "city") THEN
        RAISE NOTICE 'Geo Data already exists. Skipping seeding.';
        RETURN;
    END IF;

    FOR city_rec IN 
        SELECT 
            (elem ->> 'Province')::text AS "Name",
            (elem ->> 'PlateNumber')::int AS "PlateNumber",
            (elem ->> 'Coordinates')::text AS "Coordinates",
            elem -> 'Districts' AS "Districts_Json"
        FROM jsonb_array_elements(json_data) AS elem
    LOOP
        INSERT INTO "city" ("country_id", "code", "name", "coordinates")
        VALUES (225, city_rec."PlateNumber", city_rec."Name", city_rec."Coordinates")
        RETURNING "Id" INTO current_city_id;

        -- 2. ADIM: İLÇELERİ KAYDET (DISTRICTS)
        FOR district_rec IN
            SELECT 
                (district_elem ->> 'District')::text AS "Name",
                (district_elem ->> 'Coordinates')::text AS "Coordinates",
                district_elem -> 'Towns' AS "Towns_Json"
            FROM jsonb_array_elements(city_rec."Districts_Json") AS district_elem
        LOOP
            INSERT INTO "district" ("city_id", "name", "coordinates")
            VALUES (current_city_id, district_rec."Name", district_rec."Coordinates")
            RETURNING "Id" INTO current_district_id;
            
            -- 3. ADIM: MAHALLE/SEMTLERİ KAYDET (NEIGHBORHOODS)
            FOR town_rec IN
                SELECT 
                    (town_elem ->> 'Town')::text AS "Name",
                    (town_elem ->> 'ZipCode')::text AS "ZipCode"
                FROM jsonb_array_elements(district_rec."Towns_Json") AS town_elem
            LOOP
                INSERT INTO "neighborhood" ("district_id", "name", "zip_code")
                VALUES (current_district_id, town_rec."Name", town_rec."ZipCode");
            END LOOP;
        END LOOP;
    END LOOP;
    
    RAISE NOTICE 'Geo Data seeding completed successfully.';

END $$;