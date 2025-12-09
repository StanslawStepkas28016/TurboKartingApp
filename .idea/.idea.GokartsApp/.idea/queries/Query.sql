SELECT * FROM "Gokart" 
    JOIN public."Ride" R on "Gokart"."IdGokart" = R."IdGokart"
    JOIN public."RideStatus" RS on R."IdRideStatus" = RS."IdRideStatus";
    
UPDATE "Ride" SET "RideStartTime" = timestamp '2025-12-01 18:08:45.803347 +00:00' WHERE "IdRide" = '8f86bd7f-ef66-485d-9091-45840db57ac8';

SELECT * FROM "Ride";