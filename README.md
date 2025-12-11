# TurboKartingApp

**TurboKartingApp** is a RESTful API written using ASP .NET Core 9,
utilizing SignalR for real-time communication with the client and a PostgreSQL DB for data persistence.

This application is utilized by a Shopify
App [TurboKartingManager](https://github.com/StanslawStepkas28016/TurboKartingManager) for managing gokarts and rides
related data.
It allows an Employee of a gokart track to manage their gokarts data and rides data.
One of the core features of this project is real-time updates for end clients, who can see the current traffic on the
track.

This project was built as a part of a final project in the CMS course at PJATK.

## Available endpoints

- `[POST]/api/gokarts`, used for adding a gokart and its associated data, utilized in a Form in the Shopify's dashboard.
- `[GET]/api/gokarts/dashboard`, used for retrieving paginated gokart related data used by an Employee in the
  Shopify's dashboard.
- `[POST]/api/gokarts/data/{idGokart:guid}`, used for modifying gokart related data, utilized in a Form in the Shopify's
  dashboard.


- `[POST]/api/rides/{idGokart:guid}`, used for assigning a ride to a specific gokart, also utilized in the Shopify's
  dashboard.
  After a ride is added, a message is being sent to the client, utilizing the SignalR's `HubContext`.
- `[GET]/api/rides/dashboard`, used for retrieving paginated ride related data used by an Employee in the
  Shopify's dashboard.
- `[POST]/api/rides/data/{idRide:guid}`, used for modifying ride related data, utilized in a Form in the Shopify's
  dashboard. After a modification is performed, a message is being sent to the client, utilizing the SignalR's
  `HubContext`.
- `[GET]/api/rides/non-riding`, used for retrieving non-paginated data of non-riding gokarts, utilized by one of the
  form fields in the Shopify's dashboard.
- `[GET]/api/rides/client-ui`, used for retrieving paginated data of in-progress rides, utilized by a Shopify store and
  their end users.

## Architecture

- `Clean Architecture`, following **SOLID** practices and ensuring minimal coupling between each layer.

## Deployment

In order to deploy the application you can build a docker image, using the `Dockerfile` provided in the root of the
solution.
A detailed deployment strategy used for this specific application is described at
the [TurboKartingManager](https://github.com/StanslawStepkas28016/TurboKartingManager) repository's `README` file.