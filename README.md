<div align="center">

  <img src="assets/logo.png" alt="Kingsway Delivery Logo" width="700"/>

  # Kingsway Delivery System
  ### Advanced Logistics Management Solution

  <p>
    <img src="https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=dotnet&logoColor=white" />
    <img src="https://img.shields.io/badge/WPF-Windows-0078D7?style=flat&logo=windows&logoColor=white" />
    <img src="https://img.shields.io/badge/C%23-12.0-239120?style=flat&logo=c-sharp&logoColor=white" />
    <img src="https://img.shields.io/badge/Architecture-Layered-orange" />
  </p>

  <p>
    <b>A robust N-Tier desktop application for simulation and management of courier logistics. <br>
    Features asynchronous multi-threading, geospatial routing, and complex state management.</b>
  </p>

</div>

---

## ✨ Key Features
- Multi-threaded simulation engine
- Real-world geospatial routing
- Layered enterprise architecture
- Live UI updates with observer pattern

---

## 🧠 Design Patterns Implemented
- Factory Pattern
- Singleton Pattern
- Observer Pattern
- Layered Architecture
- State Machine

---

## 📖 System Overview

**Kingsway Delivery** is a smart **Desktop Application** designed to simulate and manage a **courier service**. The system handles courier fleet management, live order tracking, and smart routing based on geolocation.

Developed as a comprehensive **Mini-Project** for the **Windows Systems Programming** course, this solution demonstrates scalable architecture, clean code principles, and advanced usage of the .NET ecosystem.

<br/>

<div align="center">
  <h3>🚀 Watch the System in Action</h3>
  <img src="assets/demo.gif" alt="System Simulation Demo" width="800" />
</div>

<br/>

---

## 🚀 Technical Highlights

* **Operational Management Interface:** A comprehensive WPF UI utilizing **Data Binding** and **Observer Pattern** to manage Couriers, Orders, and Deliveries with real-time updates.
* **Geospatial Integration:** Implements **LocationIQ API** to calculate real-world geodesic distances and estimate arrival times based on travel mode (Car, Motorcycle, Bicycle, Walking).
* **Asynchronous Simulation Engine:** A custom-built, multi-threaded simulator using **.NET Tasks (async/await)** to model system behavior and order lifecycles without blocking the UI thread.
* **Business Logic Layer (BL):** Enforces complex delivery constraints, smart courier allocation, and robust state management with automatic retry logic for failed deliveries.
* **Data Access Layer (DAL):** Flexible architecture using **Factory Pattern** to support multiple data sources (XML files vs. In-Memory Lists) with thread-safe implementation.

---

## 🏗️ Architecture

The solution adheres to a strict **N-Tier Architecture**, ensuring modularity, testability, and separation of concerns.

<div align="center">
  <img src="assets/architecture.png" alt="System Architecture Diagram" width="850" />
</div>

* **DAL (Data Access Layer):** Abstracted using the **Factory Design Pattern** to support interchangeable storage modes (XML vs. In-Memory Lists), ensuring thread-safe **Singleton** access.
* **BL (Business Logic Layer):** Encapsulates the system's intelligence, including **Geospatial routing algorithms**, courier suitability logic, and the **Order State Machine**.
* **PL (Presentation Layer):** A responsive WPF user interface leveraging **Data Binding** and event-driven updates (Observer Pattern) to visualize the simulation in real-time.

---

## 🚦 Simulation & Concurrency

A key dynamic feature of the system is the **Simulator**, designed to run autonomously on a background thread. It drives the real-time progression of the system by triggering state changes and simulating courier activity.

### Simulator Workflow
The simulator operates via a `System Clock` mechanism, updating the Business Logic which subsequently notifies the Presentation Layer via event subscriptions.

<div align="center">
  <img src="assets/simulator_flow.png" alt="Simulator Workflow" width="850" />
</div>

### Order Lifecycle (State Machine)
The system enforces a deterministic state machine for all orders. A notable implementation is the "Return Loop" for failed deliveries, ensuring robust error handling.

<div align="center">
  <img src="assets/state_machine.png" alt="Order State Machine" width="850" />
</div>

---

## 🔑 Default Credentials

To access the system dashboard, use the pre-configured Manager account:

**👨‍💼 Manager Access**
* User ID: `123456789`
* Password: `ABC123TRE678`

> **Tip:** To test the **Courier Interface**, log in as Manager, go to "Couriers", add a new courier, and then use those new credentials to log in.

---

## ⚙️ Installation & Configuration

> ⚠️ **Security Note:** This project requires external API keys and encryption secrets which are excluded from source control. You must configure them manually to run the application.

### 1. Clone the Repository
```bash
git clone https://github.com/Chani-Glukhov/KingswayDelivery
```

### 2. Configure API Secrets
* Obtain a free API Token from [LocationIQ](https://locationiq.com/).
* Navigate to the **`BL`** project directory.
* Locate the file **`Secrets.Template.cs`**.
* **Create a copy** of this file and rename it to **`Secrets.cs`**.
* Insert your keys into the static class:
    ```csharp
    public static class Secrets
    {
        // 1. Get a free token from: LocationIQ
        internal const string LocationIqApiKey = "PUT_YOUR_KEY_HERE";

        // 2. Default encryption key for the pre-seeded accounts:
        // (Changing this key will render existing accounts inaccessible)
        internal const string EncryptionKey = "Kingsway_Demo_Key_For_Project_26";
    }
    ```

### 3. Build & Run
* Open the solution in **Visual Studio 2022**.
* Set the **`PL`** project as the **Startup Project**.
* Build the solution (**Ctrl+Shift+B**) and Run (**F5**).

---

## 👩‍💻 Authors

**Hannah Leah Glukhov**  
B.Sc. Computer Science Student

📫 LinkedIn: https://www.linkedin.com/in/hannah-leah-glukhov 

💼 GitHub: https://github.com/Chani-Glukhov

   


**Shoshana Golan**  
B.Sc. Software Engineering Student

📫 LinkedIn: https://www.linkedin.com/in/shoshana-golan

💼 GitHub: https://github.com/shoshanaGolan
