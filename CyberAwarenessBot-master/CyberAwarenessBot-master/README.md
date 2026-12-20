# HAPPYCODER Cyber Awareness Bot

A Windows desktop chatbot that teaches everyday cybersecurity. Users chat with the bot about common online threats, take a quiz, manage a list of security tasks with reminder dates (saved in a database), and review a log of everything the bot has done. It is built with **C#**, **WPF** and **SQL Server LocalDB**.

This is Part 3 of a Programming 2A project. Part 2 was a simple question-and-answer chatbot. Part 3 adds task management, a quiz, natural-language intent detection and activity logging.

## Contents

1. [Features](#features)
2. [Interface](#interface)
3. [Tech stack](#tech-stack)
4. [Requirements](#requirements)
5. [Setup](#setup)
6. [How to use the bot](#how-to-use-the-bot)
7. [Command reference](#command-reference)
8. [Project structure](#project-structure)
9. [How it works](#how-it-works)
10. [Database](#database)
11. [Cybersecurity chatbot](#cybersecurity-chatbot)
12. [Quiz](#quiz)
13. [Activity log](#activity-log)
14. [Troubleshooting](#troubleshooting)
15. [Known limitations](#known-limitations)
16. [Part 2 vs Part 3](#part-2-vs-part-3)
17. [Author](#author)

## Features

| Area | What it does |
|---|---|
| **Cybersecurity chatbot** | Answers questions on 10 security topics, detects the user's mood, and continues a topic when asked for more |
| **Task manager** | Add, view, complete and delete tasks, with optional reminder dates, stored in SQL Server LocalDB |
| **Quiz** | 14 randomly ordered questions, instant feedback with explanations, and a final score |
| **NLP simulation** | Works out what the user wants from everyday phrasing, and extracts task text and dates from sentences |
| **Activity log** | Timestamped record of logins, messages, tasks and quizzes, viewable in the chat |
| **Memory** | Remembers the user's favourite topic between sessions in a text file |
| **Voice** | Optional spoken replies using the Windows speech engine, plus an optional welcome sound |

## Interface

The window has two screens.

**Login screen**
- The user types their name and clicks **Enter Chat** (or presses Enter).
- The name must be at least 2 characters and may contain letters only. It is shown in capitals.

**Chat screen**
- **Sidebar:** the user's name, a mood indicator, the action buttons (**START QUIZ**, **MY TASKS**, **ACTIVITY LOG**, **HELP**), the quick-topic buttons, and the tools (**Clear Chat**, **Memory Recap**, **Voice Toggle**, **Exit**).
- **Chat area:** the conversation, with a text box and a **SEND** button at the bottom.

The window can be dragged by its title bar and has minimise and close buttons.

## Tech stack

- **Language:** C# (.NET Framework 4.7.2)
- **UI:** WPF (XAML)
- **Database:** SQL Server Express LocalDB, accessed with ADO.NET
- **Speech:** `System.Speech` (Windows text-to-speech) and `System.Media.SoundPlayer`
- **Text processing:** LINQ and regular expressions

## Requirements

- **Windows 10 or 11.** The app uses WPF and `System.Speech`, so it does not run on macOS or Linux.
- **Visual Studio 2022** with the **.NET desktop development** workload.
- **.NET Framework 4.7.2** developer pack.
- **SQL Server Express LocalDB**, installed with Visual Studio's data storage and processing components.

## Setup

### 1. Get the code

```
git clone https://github.com/<your-username>/CyberAwarenessBot.git
```

Open `CyberAwarenessBot.slnx` in Visual Studio. If your version cannot open `.slnx` files, open `CyberAwarenessBot.csproj` directly instead.

### 2. Create the database

The app connects to this LocalDB database, defined in `TasksRepository.cs`:

```
Data Source=(localdb)\MSSQLLocalDB; Initial Catalog=CyberBot; Integrated Security=True;
```

In Visual Studio, open **View → SQL Server Object Explorer**, expand **(localdb)\MSSQLLocalDB**, right-click it and choose **New Query**. Run:

```sql
CREATE DATABASE CyberBot;
GO
USE CyberBot;
GO
CREATE TABLE dbo.userTasks (
    taskid           INT IDENTITY(1,1) PRIMARY KEY,
    taskTitle        NVARCHAR(200)  NOT NULL,
    taskDescription  NVARCHAR(MAX)  NULL,
    taskReminderDate DATETIME       NULL,
    isCompleted      BIT            NOT NULL DEFAULT 0
);
```

Optional files in the project:
- `dbo.userTasks.data.sql` adds four sample tasks.
- `SQLQuery1.sql` runs `select * from userTasks;` so you can check what is stored.

### 3. Optional: welcome sound

When a user logs in, the app plays `Audio\HAPPYCODERAWARENESSBOT.wav` if the file exists next to the program. To use it, create an `Audio` folder in the project, add the `.wav` file, and set its **Copy to Output Directory** property to **Copy if newer**. If the file is missing, the app skips it and carries on.

### 4. Run

Press **F5** in Visual Studio, enter your name, and click **Enter Chat**.

## How to use the bot

A short example session:

```
You:        Tell me about phishing
HAPPYCODER: Never click links in suspicious emails. Hover over the link to see the real URL...

You:        tell me more
HAPPYCODER: (a different phishing tip)

You:        I'm worried about my accounts
HAPPYCODER: It's completely normal to feel worried about online threats...

You:        add task, Enable 2FA, Set up two-factor authentication, 25/06/2026
HAPPYCODER: Task added successfully! Title: Enable 2FA ...

You:        show tasks
You:        complete task 1
You:        start quiz
You:        show log
```

## Command reference

The bot looks for keywords in the message, so the wording does not have to match exactly.

### Tasks

| Say | What happens |
|---|---|
| `add task, Title, Description` | Adds a task. The first comma separates the title from the description. |
| `add task, Title, Description, 25/06/2026` | Adds a task with a reminder date. |
| `remind me to update my password tomorrow` | Adds a task and reads the date from the sentence. |
| `show tasks`, `my tasks`, `view tasks` | Lists all tasks with ID, status, title, description and reminder. |
| `complete task 3` | Marks the task with ID 3 as completed. |
| `delete task 3` | Deletes the task with ID 3. |

The ID is the last number in your message, so `complete task 3` and `mark done 3` both work.

### Quiz, log and help

| Say | What happens |
|---|---|
| `start quiz`, `quiz me`, `take quiz` | Starts the quiz. Answer by typing the option number. |
| `show log`, `activity log` | Shows the most recent bot activity. |
| `help`, `what can you do` | Lists the available commands. |

### Chat and memory

| Say | What happens |
|---|---|
| `Tell me about [topic]` or just the topic name | Gives a tip about that topic. |
| `tell me more`, `explain more`, `elaborate` | Gives a different tip on the last topic. |
| `I'm interested in [topic]` | Saves your favourite topic to `memory.txt`. |
| `hello`, `how are you`, `what is your name` | Small talk. |

### Sidebar buttons

**START QUIZ**, **MY TASKS**, **ACTIVITY LOG** and **HELP** run the same commands. The topic buttons fill in "Tell me about ..." for you. **Clear Chat** empties the chat, **Memory Recap** shows your saved topic, **Voice Toggle** turns spoken replies on or off, and **Exit** closes the app.

## Project structure

```
CyberAwarenessBot/
├── MainWindow.xaml            Window design: login screen, sidebar and chat area
├── MainWindow.xaml.cs         Main logic: login, message handling, topics, sentiment, memory, voice
├── App.xaml / App.xaml.cs     Application entry point
├── NLPSimulator.cs            Intent detection, fuzzy matching, text and date extraction
├── TasksRepository.cs         Database access for tasks
├── QuizGame.cs                Quiz questions, scoring and summary
├── ActivityLogger.cs          Activity log and statistics
├── dbo.userTasks.data.sql     Sample task data (optional)
├── SQLQuery1.sql              Query to view all tasks
├── App.config                 Targets .NET Framework 4.7.2
├── CyberAwarenessBot.csproj   Project file
├── CyberAwarenessBot.slnx     Solution file
└── Properties/                Assembly info, resources and settings
```

### Main classes

| Class | File | Role |
|---|---|---|
| `MainWindow` | `MainWindow.xaml.cs` | Handles the UI and routes each message to the right feature |
| `NLPSimulator` | `NLPSimulator.cs` | Turns a message into an intent, task text, date or topic |
| `TasksRepository` | `TasksRepository.cs` | Reads and writes tasks in SQL Server |
| `UserTasks` | `TasksRepository.cs` | A task: ID, title, description, reminder date, completed flag |
| `QuizGame` | `QuizGame.cs` | Holds the questions, tracks the score, and raises events |
| `QuizQuestion` | `QuizGame.cs` | One question, its options, the correct answer and an explanation |
| `ActivityLogger` | `ActivityLogger.cs` | Stores and formats log entries |
| `ActivityCategories` | `ActivityLogger.cs` | Constants for log categories |

## How it works

When the user presses **SEND**, `send_question()` runs this flow:

1. If the message is empty, show an error and stop.
2. Show the message in the chat and clear the text box.
3. If it contains "interested in", save the topic to `memory.txt`.
4. Ask `NLPSimulator.detectIntention()` what the user wants, and log the message.
5. If the intent is a task, quiz, log, help or greeting command, run it and stop.
6. If a quiz is running, treat the message as an answer (1 to 4) and stop.
7. Otherwise, detect the topic and mood, build a reply, show it, and speak it if voice is on.

### Natural language processing (simulated)

This is rule-based. It does not use machine learning.

**Intent detection** checks the message against keyword lists:

| Intent | Example keywords |
|---|---|
| `add_task` | add task, create task, new task |
| `set_reminder` | remind me, set reminder, remind in |
| `show_tasks` | show tasks, my tasks, view tasks |
| `complete_task` | complete task, mark done, finish task |
| `delete_task` | delete task, remove task, erase task |
| `start_quiz` | start quiz, quiz me, take quiz |
| `show_log` | show log, activity log, what have you done |
| `help` | help, what can you do, options |
| `interested_in` | interested in, i like, teach me about |
| `greeting` | hello, hi, good morning |
| `how_are_you` | how are you, what's up |
| `what_is_name` | what is your name, who are you |

If nothing matches exactly, **fuzzy matching** compares individual words and accepts an intent when at least 70% of a phrase's words match. This catches small variations in wording.

**Text extraction** removes the command phrase ("add task", "remind me to", and so on) and keeps the rest as the task text. If the text contains a comma, the part before the first comma becomes the title and the rest becomes the description.

**Date extraction** understands:

| Written as | Result |
|---|---|
| `today`, `now` | The current date and time |
| `tomorrow` | One day from now |
| `in 3 days` | Three days from now |
| `in 2 weeks` | Fourteen days from now |
| `in 1 month` | One month from now |
| `25/06/2026` or `on 25/06/2026` | 25 June 2026 (day/month/year) |

## Database

**Table `dbo.userTasks`**

| Column | Type | Notes |
|---|---|---|
| `taskid` | `INT IDENTITY` | Primary key, generated automatically |
| `taskTitle` | `NVARCHAR` | Short title |
| `taskDescription` | `NVARCHAR` | Longer description |
| `taskReminderDate` | `DATETIME` | Optional, `NULL` when there is no reminder |
| `isCompleted` | `BIT` | `0` = pending, `1` = completed |

**`TasksRepository` methods**

| Method | What it does |
|---|---|
| `AddTask(title, description, reminderDate)` | Inserts a new pending task |
| `GetAllTasks()` | Returns all tasks, pending first, then by reminder date |
| `MarkTaskCompleted(id)` | Sets `isCompleted` to 1 |
| `markTaskPending(id)` | Sets `isCompleted` back to 0 |
| `DeleteTask(id)` | Deletes one task |
| `DeleteCompletedTasks()` | Deletes every completed task and returns how many were removed |
| `viewPendingTasks()` | Returns only pending tasks |
| `getTaskById(id)` | Returns one task |

Queries use parameters (`@title`, `@taskId` and so on), which protects against SQL injection. To use a different server, change the connection string at the top of `TasksRepository.cs`.

## Cybersecurity chatbot

### Topics

Each topic has three tips. The bot picks one at random, and picks a different one if the user asks for more.

| Topic | Words that trigger it (examples) |
|---|---|
| Phishing | phishing, fake emails, suspicious email |
| Malware | malware, virus, spyware, adware, trojan |
| Ransomware | ransomware, encrypt files, pay ransom |
| Social engineering | social engineering, manipulation, impersonate |
| Password safety | password, passphrase, strong password, login |
| Safe browsing | safe browsing, https, safe website |
| 2FA | 2fa, two factor, mfa, authenticator |
| Data breaches | data breach, leak, compromised |
| Firewalls | firewall, network security, block traffic |
| Encryption | encryption, encrypt, decrypt, cipher |

If the user has saved a favourite topic and asks about it, the bot adds a short personal note to the reply.

### Mood detection

The bot checks for feeling words and opens its reply with a supportive line before the tip. The mood dot in the sidebar changes colour to match.

| Mood | Words detected |
|---|---|
| Worried | worried, anxious, nervous, unsure, afraid |
| Frustrated | frustrated, annoyed, angry, confused, stuck |
| Scared | fear, panic, scared, mistake |

### Memory

`I'm interested in [topic]` saves the topic to `memory.txt`, which is loaded again the next time the app starts. The file is created in the program's working folder (for example `bin\Debug`). Delete it to forget the topic.

## Quiz

- **14 questions:** 7 multiple choice and 7 true/false.
- Questions come in a new random order every time.
- The user answers by typing the number of their choice.
- After each answer the bot says whether it was correct and shows an explanation.
- Topics covered include strong passwords, phishing signs, HTTPS, 2FA, ransomware, social engineering, public Wi-Fi, backups, password reuse and antivirus.

| Score | Message |
|---|---|
| 80% or more | Excellent |
| 60% to 79% | Great job |
| Below 60% | Keep learning |

## Activity log

The bot records significant actions as `[time] Category: Action`, with details underneath.

```
========== ACTIVITY LOG ==========
  [14:32:15] System: Application started
  [14:32:45] Login: User Logged In
    Details: User: NTOKOZO
  [14:34:20] Task: Task Added (NLP)
    Details: Task: 'Update password'
```

- **Categories:** Task, Quiz, NLP, System, Chat, User, Error, Reminder, General, Login.
- **Capacity:** the latest 60 entries are kept. When full, the oldest entry is dropped.
- **Display:** type `show log` or press **ACTIVITY LOG** to see the most recent entries.
- The log is held in memory, so it starts empty each time the app is opened.
- `ActivityLogger` can also filter by category and calculate statistics, such as totals per category.

## Troubleshooting

| Problem | Fix |
|---|---|
| "Cannot open database CyberBot" | Create the database and table using the SQL in [Setup](#setup). |
| Tasks fail with a connection error | Check that LocalDB is installed. Run `sqllocaldb info` in a command prompt and look for `MSSQLLocalDB`. |
| Visual Studio can't open the `.slnx` file | Update Visual Studio 2022, or open `CyberAwarenessBot.csproj` instead. |
| `System.Speech` could not be found | Install the .NET desktop development workload and check the project references `System.Speech`. |
| No voice | Press **Voice Toggle** to switch it on. Windows needs a speech voice installed. |
| No welcome sound | Add `Audio\HAPPYCODERAWARENESSBOT.wav` and copy it to the output folder. |
| The date isn't picked up | Write dates as `dd/mm/yyyy`, or say "tomorrow" or "in 3 days". |
| "Name must only contain letters" | Use letters only on the login screen. Spaces and hyphens are not accepted. |

## Known limitations

- **Password topic:** the keyword list produces the topic name `password`, but the tips are stored under `password safety`, so asking about passwords can return the general tip instead of a password tip.
- **Social engineering:** the keyword list has a spelling mistake (`social enginnering`), which causes the same problem for that topic.
- **Scams and privacy:** these appear as quick-topic buttons and in the help text, but have no tips of their own yet.
- **Reminders:** reminder dates are stored and shown in the task list, but the app does not send alerts.
- **Task IDs:** completing or deleting uses the database ID, and IDs are not renumbered after a deletion.
- **Windows only**, because of WPF and `System.Speech`.
- **Activity log** is not saved after the app closes.
- The NLP is keyword-based, so very unusual wording may not be understood.

## Part 2 vs Part 3

| Feature | Part 2 | Part 3 |
|---|---|---|
| Chatbot responses | Yes | Yes (improved) |
| Topic and mood detection | Yes | Yes |
| Quick topics | Yes | Yes |
| Voice output | Yes | Yes |
| Memory (text file) | Yes | Yes |
| Task management | No | Yes (SQL database) |
| Reminders | No | Yes |
| Quiz game | No | Yes |
| NLP simulation | No | Yes |
| Activity logging | No | Yes |

## Author

**Ntokozo Happiness Tshabalala** 
Diploma in Software Development, Programming 2A
Rosebank College, Braamfontein
