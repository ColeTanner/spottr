# Spottr

A web-based workout tracker that helps groups of friends stay consistent
with their fitness goals through friendly competition. Users can log strength
and cardio workouts, create or join groups with join codes, share single
workouts across multiple groups, track standings on dynamic leaderboards,
and earn challenge trophies.

**Live Application:** https://spottr-fitness.vercel.app/login

## Tech Stack
* **Frontend:** Vue 3, TypeScript, Vuetify, Vite (Hosted on Vercel)
* **Backend:** C#, ASP.NET Core (.NET 10), Entity Framework Core (Hosted on Render)
* **Database:** PostgreSQL (Supabase / Neon)

## Prerequisites
* Node.js (v20+)
* .NET 10 SDK

## Running the Application

You can access the live hosted version of Spottr directly without running
anything locally at: https://spottr-fitness.vercel.app/login

To run the application locally, follow the steps below:

### 1. Run the Backend API (`Spottr.API`)
The backend uses the PostgreSQL connection string configured in
`Spottr.API/appsettings.json` (or `appsettings.Development.json`). Navigate to
the API project directory and start the server:

```bash
cd Spottr.API
dotnet run
```

The API will start locally (check the console output for the local URL/port,
e.g., `http://localhost:5000` or `https://localhost:7001`).

### 2. Run the Frontend Client (`Spottr-Client`)
Open a new terminal, navigate to the Vue client directory, install
dependencies, and start the Vite development server:

```bash
cd Spottr-Client/spottr-client
npm install
npm run dev
```

*(If needed, set `VITE_API_BASE_URL` in a `.env.local` file inside
`Spottr-Client/spottr-client` to point to your local API URL.)*

Open the local URL displayed in your terminal (typically
`http://localhost:5173`) to view the application.
