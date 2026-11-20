SELECT tablename FROM pg_catalog.pg_tables WHERE schemaname='public' ORDER BY tablename;
SELECT * FROM "__EFMigrationsHistory" ORDER BY "MigrationId";
SELECT count(*) FROM "Users";
SELECT count(*) FROM "Roles";
SELECT count(*) FROM "Organizations";
SELECT count(*) FROM "Conversations";
SELECT count(*) FROM "Messages";
