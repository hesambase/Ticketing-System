
# Offline Ticketing System API

The offline ticketing system 

## How to Run the Project
1. Ensure you have the .NET 8 SDK installed.
2. Restore dependencies:
   
   dotnet restore
  
3. Apply database migrations (creates the SQLite DB):
   
   dotnet ef database update
  
4. Run the API:
  
   dotnet run
   
   The API will be available at `http://localhost:5000`

## How to Seed the Database with Initial Data
To create one admin and one employee user for testing:
1. Start the API.
2. Send a POST request to `/seed/users` 

   This will create:
   - Admin: `admin@Test` / `adminTest`
   - Employee: `employee@Test` / `employeeTest`
   (If users already exist, this endpoint will return an error.)

## Endpoints
- `POST /auth/login` – Login and receive JWT
- `POST /tickets` – Create ticket (Employee)
- `GET /tickets/my` – List my tickets (Employee)
- `GET /tickets` – List all tickets (Admin)
- `PUT /tickets/{id}` – Update ticket (Admin)
- `GET /tickets/stats` – Ticket statistics (Admin)
- `GET /tickets/{id}` – Get ticket details (creator or assigned admin)
- `DELETE /tickets/{id}` – Delete ticket (Admin)


