SELECT * FROM "Gokart";

DELETE FROM "Gokart";

UPDATE "Gokart" SET "IsRiding" = 'false' WHERE "IsRiding" = 'true'
UPDATE "Gokart" SET "IsRiding" = 'true' WHERE "IsRiding" = 'false'