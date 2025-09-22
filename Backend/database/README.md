# Database Scripts

Run order:
1. `ddl.sql`
2. `seed.sql`

Commands (Neon):
```
psql "<neon_connection_string>" -f ddl.sql
psql "<neon_connection_string>" -f seed.sql
```