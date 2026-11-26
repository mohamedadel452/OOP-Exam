# Examination Management System (OOP & Clean Architecture in C#)

A robust, modular, and extensible console-based **Examination Management System** built with **C# (.NET 10)** demonstrating advanced **Object-Oriented Programming (OOP)**, **Clean Architecture**, and **Design Principles (SOLID / KISS / DRY)**.

---

## 📌 Project Overview

The system simulates an academic examination workflow where subjects can host either **Final Exams** or **Practical Exams**. Questions support both **Multiple Choice (MCQ)** and **True / False** formats with automated answer validation, real-time stopwatch timing, and instant grading.

The project was engineered with an emphasis on **Separation of Concerns**, **Information Expert**, and **Pure Polymorphism**, completely avoiding redundant code and over-engineered patterns.

---

## 🚀 Key Features

- **Polymorphic Exam Architecture**: Supports different exam types (`FinalExam`, `PracticalExam`) inheriting from an abstract `Exam` base.
- **Polymorphic Question Engine**: Supports multiple question types (`McqQuestion`, `TrueFalseQuestion`) inheriting from an abstract `Question` base.
- **Dynamic Question Creation**: Abstract `Create(int questionNumber)` method enabling each question subtype to encapsulate its own console interaction.
- **High-Performance Single-Pass Grading**: Calculates total marks, user score, and formats results in a single $O(N)$ traversal.
- **Precision Timing**: Integrated `System.Diagnostics.Stopwatch` measuring exact exam duration.
- **Defensive Console Validation**: Centralized `Validator` helper ensuring clean, type-safe user inputs without unhandled runtime exceptions.
- **Clean Entry Point**: Concise `Main` method operating at a high level of abstraction via modular helper methods.

---

## 🏛️ Architecture & OOP Concepts Demonstrated

### 1. Object-Oriented Principles
| Principle | Implementation |
|---|---|
| **Abstraction** | `Exam` and `Question` abstract base classes defining contracts (`ShowExam`, `CreateQuestions`, `Create`). |
| **Polymorphism** | `Questions[i].Create(i + 1)` and `Questions[i].DisplayResult()` dispatch dynamically to the runtime type. |
| **Inheritance** | `FinalExam` & `PracticalExam` extend `Exam`; `McqQuestion` & `TrueFalseQuestion` extend `Question`. |
| **Encapsulation** | Strict property accessors, protected helpers, and private execution state (`TakeExam`, `ShowResults`). |

### 2. Design Principles & Clean Code
- **Single Responsibility Principle (SRP)**: Each class has one well-defined responsibility:
  - `Subject`: Manages subject details and exam associations.
  - `Exam`: Handles exam execution, timing, and score reporting.
  - `Question`: Manages question metadata, answers, and choices.
  - `Validator`: Centralizes defensive console input parsing.
- **Separation of Concerns (SoC)**: Exam classes do not know how question choices or inputs are collected. Each question subclass encapsulates its own setup.
- **Information Expert**: Question classes manage and validate their own answers and choices.
- **Don't Repeat Yourself (DRY)**: Common question inputs (`Body`, `Mark`) are centralized in `Question.SetQuestionDetails`.
- **KISS (Keep It Simple, Stupid)**: Dead code, unused constructors, redundant loops, and unnecessary exception throwing were systematically eliminated.

---

## 📂 Project Structure

```text
OOP-Exam/
├── OOP-Exam.sln                  # Visual Studio Solution
├── OOP-Exam/
│   ├── OOP-Exam.csproj           # .NET 10 Project File
│   ├── Program.cs                # Entry point & exam workflow orchestrator
│   ├── Subject.cs                # Subject entity & exam initiator
│   ├── Exam.cs                   # Abstract base exam class (timing, scoring)
│   ├── FinalExam.cs              # Final exam implementation (MCQ + True/False)
│   ├── PracticalExam.cs          # Practical exam implementation (MCQ only)
│   ├── Question.cs               # Abstract base question class
│   ├── McqQuestion.cs            # 4-choice Multiple Choice question
│   ├── TrueFalseQuestion.cs      # 2-choice True/False question
│   ├── Answer.cs                 # Answer model (ID + text)
│   └── Validator.cs              # Defensive console input validator
├── .gitignore                    # Standard .NET git ignore rules
└── README.md                     # Comprehensive project documentation
```

---

## 🛠️ Tech Stack & Skills

- **Language**: C# (.NET 10.0)
- **Paradigm**: Object-Oriented Programming (OOP)
- **Patterns**: Template Method, Factory Abstraction, Polymorphism
- **Tooling**: Visual Studio 2022 / 2026, .NET CLI, Git
- **Testing**: End-to-end console simulation and validation

---

## 💻 How to Run

### Prerequisites
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download) installed on your system.

### Build and Run via CLI
```bash
# Clone the repository
git clone https://github.com/mohamedadel452/OOP-Exam.git

# Navigate to project directory
cd OOP-Exam

# Build the solution
dotnet build OOP-Exam.sln

# Run the console application
dotnet run --project OOP-Exam/OOP-Exam.csproj
```

### Run via Visual Studio
1. Open `OOP-Exam.sln` in Visual Studio.
2. Select `Debug` / `Any CPU`.
3. Press `F5` or `Ctrl + F5` to run.

---

## 👤 Author

**Mohamed Adel**  
Computer Science Student @ Ain Shams University  
- GitHub: [@mohamedadel452](https://github.com/mohamedadel452)
