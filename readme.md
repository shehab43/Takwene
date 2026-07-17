# 02_How to run the project

This guide provides instructions on how to set up and run both the backend (Web API) and the frontend (Angular) of the Takwene project.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js](https://nodejs.org/) (version 18 or later recommended)
- [Angular CLI](https://v17.angular.io/cli) (depending on the Angular version used)
- SQL Server (LocalDB or a local Developer instance)

---

## 1. Backend (Web API)

The backend is an ASP.NET Core Web API, utilizing Entity Framework Core for data access.

### Database Setup
1. Ensure your local SQL Server is running. The default connection string in `Web.Api/appsettings.json` connects to `server=.;database=takwene;`.
2. Open a terminal in the `Web.Api` directory.
3. Apply the Entity Framework migrations to create the database schema:
   ```bash
   cd Web.Api
   dotnet ef database update --project ../Infrastructure/Infrastructure.csproj
   ```
   *(Alternatively, if you are using Visual Studio, you can run `Update-Database` from the Package Manager Console while `Infrastructure` is selected as the Default Project).*

### Running the API
1. From the `Web.Api` directory, run the application:
   ```bash
   dotnet run
   ```
   *(Or open `Takwene.sln` in Visual Studio and press F5).*
2. The API will start and output the listening URLs to the console. You can browse to `/swagger` (e.g. `https://localhost:7245/swagger`) to view the API documentation and test endpoints.

---

## 2. Frontend (Angular)

The frontend is an Angular SPA located in the `TakweneFrontEnd/takweneFrontEnd` directory.

### Installation
1. Open a new terminal and navigate to the frontend folder:
   ```bash
   cd TakweneFrontEnd/takweneFrontEnd
   ```
2. Install the necessary NPM dependencies:
   ```bash
   npm install
   ```

### Running the Application
1. Start the Angular development server:
   ```bash
   npm start
   ```
   *(Or run `ng serve`).*
2. The frontend application will compile and become accessible at `http://localhost:4200/`. Ensure the backend API is running simultaneously to handle data requests.

---

## 3. Default Login Credentials

Upon the first time running the application, the database is seeded with a default Admin account:

- **Email**: `admin@takwene.com`
- **Password**: `Admin123!`

You can use these credentials to log into the frontend and access the API.
