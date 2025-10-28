CREATE USER "gokarts-db-user" WITH PASSWORD 'hardPassword1234!';

CREATE DATABASE "gokarts-db";

GRANT ALL PRIVILEGES ON DATABASE "gokarts-db" TO "gokarts-db-user";