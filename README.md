# 🎯 Xyris Problem 2 - Conference Scheduler

## 🧠 Design and Architecture

### 🗺️ Overview
This is a **conference scheduling application** that automatically organizes sessions into tracks with morning, lunch, afternoon, and sharing session time slots.

✅ The solution follows **Clean Architecture** principles for clear separation of concerns.

---

## How to Build and Run

1. Open the `.sln` file in Visual Studio 2022 or later.
2. Set the `ConsoleApp` project as the startup project.
3. Press `F5` to build and run.

---


## 🏛️ Architecture Layers

### 🧱 1. Domain Layer (`Xyris.Problem2.Domain`)
- 📦 Contains core business entities: `Session`, `ScheduledSession`, `Track`, `Schedule`
- 💡 Pure business logic, no dependencies
- ✅ Enforces business rules

### ⚙️ 2. Application Layer (`Xyris.Problem2.Application`)
- 🧠 Contains services and contracts
- 🔁 `SchedulerService`: Orchestrates scheduling
- 🧾 Interfaces for abstraction

### 🗄️ 3. Infrastructure Layer (`Xyris.Problem2.Infrastructure`)
- 💾 Implements repositories (e.g., `SessionRepository`)
- 📝 Provides hardcoded session data

### 🖥️ 4. Console UI Layer (`Xyris.Problem2.ConsoleApp`)
- 🚪 Entry point
- 🔗 Wires dependencies and executes scheduling

---

## 📋 Key Design Decisions

### ⏱️ Time Slots
- 🕘 **Morning Slot**: 9:00 AM – 12:00 PM (180 mins)
- 🍱 **Lunch Break**: 12:00 PM – 1:00 PM
- 🕐 **Afternoon Slot**: 1:00 PM – max 5:00 PM (240 mins max)
- 📢 **Sharing Session**: Starts **no earlier than 4:00 PM** and **no later than 5:00 PM**, **ends exactly at 5:30 PM**

### 🔄 Scheduling Algorithm
- 📏 Sessions sorted by descending duration
- 🎯 Greedy packing into morning and afternoon slots
- 🔃 Create additional tracks as needed

### ✔️ Validation
- ❌ Null session rejection
- 📉 Handles empty or excessive durations

---

## ✅ Assumptions

1. ⌛ Times are handled as `TimeSpan` (no time zones)
2. 🧩 Sessions are indivisible and independent
3. 🧱 Each track has identical structure
4. 🗃️ Data is hardcoded; no DB or persistence

---

## 🧪 How to Run the Application

### 🔧 Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download) installed

### 🚀 Run the App
```bash
cd Xyris-Problem2
dotnet build
dotnet run --project Xyris.Problem2.ConsoleApp
```

### 🧪 Run the Tests
```bash
dotnet test
```

---

## 📌 Expected Output

- 🔢 Multiple tracks printed in console
- 🕘 Timed sessions with accurate start times
- 🍱 Lunch and 📢 sharing sessions automatically added

---

## ✅ Test Coverage

- Entity validation and creation
- Track fitting and schedule logic
- Repository output
- Scheduler service tests
- Edge case handling (e.g., null or empty input)

---

## 📁 Project Structure

```
Xyris-Problem2/
├── Xyris.Problem2.Domain/          # 🧱 Business entities
├── Xyris.Problem2.Application/     # ⚙️ Scheduling logic
├── Xyris.Problem2.Infrastructure/  # 🗄️ Session data
├── Xyris.Problem2.ConsoleApp/      # 🖥️ Program entry point
└── Xyris.Problem2.Tests/           # 🧪 Unit tests
```

---

## 💡 Notes

- ✅ The sharing session begins between **4:00 PM and 5:00 PM**, ends at **5:30 PM**
- ✅ Afternoon sessions must not go beyond 5:00 PM to leave room for sharing session

---

🎉 **Clean Architecture** makes the system easy to maintain, extend, and test!
