create table ecommerce.log_table (
	log_text text
);

CREATE OR REPLACE FUNCTION ecommerce.get_char_specs(i_entity_type text, i_entity_id int4) 
returns table (charspeccd text, charspecvaluecd text, usevalue text, validfrom date, validthru date)  
 LANGUAGE plpgsql
AS $function$
BEGIN
  insert into ecommerce.log_table (log_text)
  values ('çağrıldı');
  insert into ecommerce.log_table (log_text)
  values ('i_entity_type = ' || i_entity_type), ('i_entity_id = ' || i_entity_id);
  return query
	select  cs.char_spec_cd, csv.char_spec_value_cd, csvu.use_value, csvu.valid_from, csvu.valid_thru from ecommerce.char_spec_use csu
	join ecommerce.char_spec cs on cs.char_spec_id = csu.char_spec_id 
	join ecommerce.char_spec_value_use csvu on csvu.char_spec_use_id = csu.char_spec_use_id 
	join ecommerce.char_spec_value csv on csv.char_spec_value_id = csvu.char_spec_value_id 
	where csu.entity_type = i_entity_type
	and csu.entity_id = i_entity_id;
END;
$function$;