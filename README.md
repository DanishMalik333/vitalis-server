# Vitalis Pulse: AI-Driven Health Orchestrator

Vitalis Pulse is a high-performance health intelligence platform that integrates real-time biometric data from **Fitbit** with **Generative AI (Gemini 1.5 Flash)** to provide proactive lifestyle recommendations.

---

## 🚀 Technical Architecture

### 🖥️ Client-Side (Angular 21)
The frontend is a modern Single Page Application (SPA) built with performance and AI interactivity in mind.

* **Signals & OnPush:** Utilizes Angular Signals for fine-grained reactivity and `ChangeDetectionStrategy.OnPush` to ensure high performance and minimal re-renders.
* **BFF Integration:** Communicates with the .NET backend via a **Functional HTTP Interceptor** that automatically prepends the API Base URL and manages secure `withCredentials` for cookie-based authentication.
* **Agentic UX:** Implements an "Analyze-on-Demand" model to optimize LLM API usage, featuring a custom typing-effect loader and state management for AI inference.
* **Adaptive UI:** A responsive CSS Grid dashboard that visualizes Fitbit biometrics (Steps, Calories, BMI) using dynamic progress tracking.

### ⚙️ Server-Side (.NET 9)
The backend acts as a secure orchestrator (BFF Pattern) between the user, the health data providers, and the LLM.

* **OAuth2 Handshake:** Fully manages the Fitbit Authorization Code Flow. It securely exchanges authorization codes for access tokens and stores them in encrypted, server-side-only cookies.
* **Data Aggregator:** A specialized `HealthController` that aggregates asynchronous requests to multiple Fitbit endpoints (Activities & Profile) into a single, unified JSON package.
* **AI Orchestration:** An `AiService` that facilitates **RAG (Retrieval-Augmented Generation)** by injecting real-time health biometrics (BMI, Steps) and pantry inventory into the Google Gemini 1.5 Flash model.
* **Resilience Logic:** Implemented local rate-limiting and local caching logic to handle LLM quota constraints and prevent `429 Too Many Requests` errors.

---

## 🔌 Data Flow Diagram



1.  **Authorization:** User redirects via .NET to Fitbit; returns with a secure session cookie.
2.  **Telemetry:** Angular requests a dashboard update; .NET fetches biometrics from Fitbit APIs.
3.  **Inference:** User triggers "Generate Tip"; .NET builds a contextual prompt (BMI + Steps + Pantry) and queries Gemini.
4.  **Delivery:** The AI insight is delivered back to the Angular Signal, triggering a UI refresh with the new recommendation.

---

## 🛠️ Local Setup

### Backend (ASP.NET Core)
1.  Navigate to the `/Vitalis.Server` directory.
2.  Configure your `appsettings.json`:
    ```json
    {
      "Authentication:Fitbit:ClientId": "YOUR_ID",
      "Authentication:Fitbit:ClientSecret": "YOUR_SECRET",
      "Gemini:ApiKey": "YOUR_GEMINI_KEY"
    }
    ```
3.  Trust development certificates: `dotnet dev-certs https --trust`.
4.  Run the server: `dotnet run`.

### Frontend (Angular)
1.  Navigate to the `/vitalis.client` directory.
2.  Update `src/environment/environment.ts` with your local .NET API URL.
3.  Install dependencies: `npm install`.
4.  Run the application: `npm start`.

---

## 📈 Future Roadmap
* **Vector Database (Qdrant):** Storing a massive library of recipes as embeddings to allow the AI to "search" for meals rather than using a hardcoded pantry list.
* **Intraday Analysis:** Implementing Fitbit's Intraday API to track heart rate variability and stress levels.
* **MCP Integration:** Transforming the .NET server into an Model Context Protocol (MCP) server for cross-platform AI agent interoperability.
