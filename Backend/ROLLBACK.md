# Rollback Guide

## Database (Neon PostgreSQL)
- To drop all tables created by `database/ddl.sql`:
```
-- Danger: destructive
drop table if exists result cascade;
drop table if exists exam cascade;
drop table if exists book_issue cascade;
drop table if exists library cascade;
drop table if exists fees cascade;
drop table if exists hostel_allocation cascade;
drop table if exists room cascade;
drop table if exists hostel cascade;
drop table if exists admission cascade;
drop table if exists guardian cascade;
drop table if exists student cascade;
drop table if exists subject cascade;
drop table if exists course cascade;
drop table if exists department cascade;
drop table if exists user_role cascade;
drop table if exists role cascade;
drop table if exists contact_details cascade;
drop table if exists "user" cascade;
-- Types
DO $$ BEGIN
  IF EXISTS (SELECT 1 FROM pg_type WHERE typname='payment_status_enum') THEN
    DROP TYPE payment_status_enum;
  END IF;
END $$;
```

- To re-apply:
```
psql "<neon_connection_string>" -f Backend/database/ddl.sql
psql "<neon_connection_string>" -f Backend/database/seed.sql
```

## Code
- Revert files via git:
```
git checkout -- Backend/
```