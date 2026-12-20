# HAPPYCODER Cybersecurity Awareness Bot: Parts 1 to 3

HAPPYCODER is a chatbot that teaches everyday cybersecurity. It was built in three stages for Programming 2A, and each part adds to the one before:

| Part | Version | What it is |
|---|---|---|
| **Part 1** | Console app | A text chatbot with a coloured ASCII logo, typing effect and a welcome sound |
| **Part 2** | WPF desktop app | The same bot in a graphical window, with mood detection, memory and voice |
| **Part 3** | WPF desktop app + database | Adds a task manager, a quiz, simulated NLP and an activity log |

This README covers all three parts, so you can see how the bot grew from a simple console program into a full desktop assistant.

## Contents

1. [Project structure](#project-structure)
2. [Part 1: Console chatbot](#part-1-console-chatbot)
3. [Part 2: GUI chatbot](#part-2-gui-chatbot)
4. [Part 3: Full cybersecurity assistant](#part-3-full-cybersecurity-assistant)
5. [Feature comparison](#feature-comparison)
6. [How the code evolved](#how-the-code-evolved)
7. [Requirements](#requirements)
8. [Setup and running](#setup-and-running)
9. [Troubleshooting](#troubleshooting)
10. [Known limitations](#known-limitations)
11. [Author](#author)

## Project structure

The three parts are separate Visual Studio projects:

```
CyberSecurityAwarenessBot/             Part 1: console app
├── Program.cs                         Entry point
├── Chatbot.cs                         All bot logic
├── HAPPYCODERAWARENESSBOT.wav         Welcome sound
├── App.config
└── .github/workflows/                 GitHub Actions build

CybersecurityAwarenessBotGUI_Part2/    Part 2: WPF app
├── MainWindow.xaml                    Window design (login, sidebar, chat)
├── MainWindow.xaml.cs                 Chatbot logic
├── App.xaml / App.xaml.cs
├── HAPPYCODERAWARENESSBOT.wav         Welcome sound
└── Properties/

CyberAwarenessBot/                     Part 3: WPF app with database
├── MainWindow.xaml / .xaml.cs         Window design and main logic
├── NLPSimulator.cs                    Intent, text and date detection
├── TasksRepository.cs                 SQL Server task storage
├── QuizGame.cs                        Quiz
├── ActivityLogger.cs                  Activity log
├── dbo.userTasks.data.sql             Sample data
├── SQLQuery1.sql                      View tasks
└── Properties/
```

All three target **.NET Framework 4.7.2** and use `System.Speech`.

---

## Part 1: Console chatbot

An interactive console program where users ask about cybersecurity topics and get a short explanation back.

### Features

- **Welcome experience:** a welcome sound, an ASCII-art logo, and a greeting that appears with a typewriter effect (one character every 25 milliseconds).
- **Name validation:** the user must enter a name of at least 2 characters, using letters, spaces and hyphens only. The bot shows a specific error for each mistake.
- **Topic answers:** type a topic and the bot replies with a definition or tip.
- **Keyword spotting:** if the whole input isn't a known topic, the bot checks each word, so "tell me about phishing" still works.
- **Help and exit:** `help` lists the topics, and `exit` ends the session at any time, including at the name prompt.
- **Colour coding:** the console uses colour to separate message types (cyan for prompts and logo, green for welcome and continue messages, yellow for the bot's name, dark grey for answers, red for errors).

### Topics and phrases it understands

| Group | Entries |
|---|---|
| Security topics | password safety, password security, phishing, safe browsing, cybersecurity tips, cyber threats, malware, ransomware, social engineering, two-factor authentication, data breaches, firewalls, encryption |
| General phrases | hello, hi, hey, how are you, what is your name, what can you do, purpose, help |

The topics are stored in a single dictionary (`cyberSecurityTopics`), so adding one is a matter of adding a line.

### How it runs

`Program.Main` creates a `Chatbot` and calls `run()`, which calls these methods in order:

| Method | What it does |
|---|---|
| `voiceGreeting()` | Plays the welcome sound |
| `ASCIILogo()` | Draws the logo |
| `greeting()` | Shows the welcome banner |
| `getUserName()` | Asks for and validates the name |
| `startConversation()` | Loops: reads a question, finds the answer, repeats until the user types `exit` |
| `TypeText()` | Prints text one character at a time |

### Other details

- Input may contain only letters, spaces and hyphens, so something like `2fa` is rejected.
- The repository includes a **GitHub Actions** workflow that builds the project on `windows-latest` when code is pushed to `master`.
- The welcome sound path is written directly into the code. See [Troubleshooting](#troubleshooting) before running it on another computer.

---

## Part 2: GUI chatbot

Part 2 moves the bot from the console into a **WPF desktop window** and makes it noticeably smarter.

### What changed from Part 1

**Interface**
- A custom window with its own title bar, borders and drop shadows, which can be dragged and has minimise and close buttons.
- A **login screen** with a robot face, a name box, styled error messages and an **Enter Chat** button.
- A **chat screen** with a sidebar, a scrollable chat area and a text box with a **SEND** button.
- A **sidebar** that shows the user's name, a **mood indicator** (a coloured dot with a label), and **quick-topic buttons**.

**Smarter conversation**
- **Many tips per topic:** each topic has three tips, chosen at random, instead of one fixed answer.
- **Keyword synonyms:** a second dictionary links everyday words to topics, so "virus", "trojan" or "spyware" all lead to malware.
- **Follow-ups:** "tell me more", "explain more", "another tip" or "elaborate" gives a different tip on the same topic.
- **Mood detection:** the bot spots worried, frustrated and scared words, opens its reply with a caring sentence, and changes the mood dot.

| Mood | Dot colour | Example words |
|---|---|---|
| None detected | Green | (neutral) |
| Worried | Gold | worried, anxious, nervous, afraid |
| Frustrated | Orange-red | frustrated, annoyed, confused, stuck |
| Scared | Red | scared, panic, fear, mistake |

**Personal touches**
- **Memory:** say "I'm interested in [topic]" and the bot saves it in `memory.txt`. It is loaded again the next time the app starts, and the bot adds a personal note when you ask about that topic.
- **Memory Recap:** shows your name, your favourite topic and the last topic discussed.
- **Voice:** the **Voice Toggle** button turns spoken replies on and off using Windows text-to-speech. The welcome sound now uses a relative path and carries on if the file is missing.
- **Tools:** **Clear Chat** empties the display without erasing memory, and **Exit** closes the app.

### Topics in Part 2

Phishing, malware, ransomware, social engineering, password safety, safe browsing, 2FA, data breaches, firewalls and encryption. The sidebar also offers quick buttons for scams, privacy, cybersecurity tips and help.

---

## Part 3: Full cybersecurity assistant

Part 3 keeps everything from Part 2 and adds four large features. Tasks are stored in a **SQL Server LocalDB** database.

### 1. Task manager

Add, view, complete and delete cybersecurity tasks, with optional reminder dates.

| Say | What happens |
|---|---|
| `add task, Enable 2FA, Set up two-factor authentication, 25/06/2026` | Adds a task with a title, description and reminder date |
| `remind me to update my password tomorrow` | Adds a task and reads the date from the sentence |
| `show tasks` | Lists every task with its ID and status |
| `complete task 3` | Marks task 3 as completed |
| `delete task 3` | Deletes task 3 |

Tasks stay saved after the app is closed.

### 2. Cybersecurity quiz

- 14 questions: 7 multiple choice and 7 true/false, in a new random order each time.
- The user answers by typing the option number.
- Every answer gets instant feedback and an explanation.
- The final score shows a percentage and a message: 80% or more is "Excellent", 60% to 79% is "Great job", and below 60% is "Keep learning".

### 3. Simulated NLP

Rule-based language understanding (no machine learning):
- **Intent detection** from keywords, such as "quiz me" or "my tasks".
- **Fuzzy matching** accepts small variations in wording.
- **Task extraction** pulls the title and description out of a sentence.
- **Date extraction** understands `today`, `tomorrow`, `in 3 days`, `in 2 weeks`, `in 1 month` and `25/06/2026`.

### 4. Activity log

- Records logins, messages, tasks and quizzes with a time and a category.
- Type `show log` or press **ACTIVITY LOG** to see the latest entries.
- Keeps the most recent 60 entries, held in memory while the app is open.

### Sidebar buttons in Part 3

**START QUIZ**, **MY TASKS**, **ACTIVITY LOG** and **HELP** are added to the Part 2 sidebar.

### How Part 3 handles a message

1. Show the message and save the topic if it says "interested in".
2. Detect the intent and log the message.
3. If it is a task, quiz, log, help or greeting command, run it.
4. If a quiz is running, treat the message as an answer.
5. Otherwise find the topic and mood, build a reply, and speak it if voice is on.

### Database

Table `dbo.userTasks` in the `CyberBot` database:

| Column | Type | Notes |
|---|---|---|
| `taskid` | `INT IDENTITY` | Primary key |
| `taskTitle` | `NVARCHAR` | Short title |
| `taskDescription` | `NVARCHAR` | Description |
| `taskReminderDate` | `DATETIME` | Optional |
| `isCompleted` | `BIT` | 0 = pending, 1 = completed |

`TasksRepository` provides `AddTask`, `GetAllTasks`, `MarkTaskCompleted`, `markTaskPending`, `DeleteTask`, `DeleteCompletedTasks`, `viewPendingTasks` and `getTaskById`. All queries use parameters to protect against SQL injection.

### Main classes

| Class | Role |
|---|---|
| `MainWindow` | UI, login, and routing of each message |
| `NLPSimulator` | Intent, text, date and topic detection |
| `TasksRepository` | Database reads and writes |
| `QuizGame` / `QuizQuestion` | Quiz questions, scoring, and quiz events |
| `ActivityLogger` | Log entries, summaries and statistics |

---

## Feature comparison

| Feature | Part 1 | Part 2 | Part 3 |
|---|---|---|---|
| Type of app | Console | WPF window | WPF window |
| Name validation | Yes | Yes (login screen) | Yes (login screen) |
| Topic answers | Yes (1 answer each) | Yes (3 random tips each) | Yes (3 random tips each) |
| Keyword synonyms | Word match only | Yes | Yes |
| Follow-up ("tell me more") | No | Yes | Yes |
| Mood detection | No | Yes | Yes |
| Quick-topic buttons | No | Yes | Yes |
| Welcome sound | Yes (fixed path) | Yes (relative path) | Yes (relative path) |
| Spoken replies | No | Yes (toggle) | Yes (toggle) |
| Memory (`memory.txt`) | No | Yes | Yes |
| Task management | No | No | Yes (SQL database) |
| Reminder dates | No | No | Yes |
| Quiz | No | No | Yes |
| NLP simulation | No | No | Yes |
| Activity log | No | No | Yes |
| Storage | None | Text file | Text file and SQL database |
| Automated build (CI) | Yes | No | No |

## How the code evolved

| Aspect | Part 1 | Part 2 | Part 3 |
|---|---|---|---|
| **Structure** | One `Chatbot` class | XAML for the design, code-behind for the logic | Logic split into separate classes (NLP, tasks, quiz, log) |
| **Flow** | A loop that waits for `ReadLine()` | Event-driven (button clicks and key presses) | Event-driven, with intent-based routing |
| **Data** | One topic dictionary | Tips dictionary and keyword dictionary | Adds a database and an activity log |
| **State** | Variables only | Variables and `memory.txt` | Variables, `memory.txt` and SQL |
| **Extending it** | Add a dictionary line | Add tips and keywords | Add intents, quiz questions or database columns |

## Requirements

- **Windows 10 or 11.** All three parts use `System.Speech`, and Parts 2 and 3 use WPF.
- **Visual Studio 2022** with the **.NET desktop development** workload.
- **.NET Framework 4.7.2** developer pack.
- **Part 3 only:** SQL Server Express LocalDB (installed with Visual Studio's data storage and processing components).

## Setup and running

### Part 1 and Part 2

1. Clone or download the project.
2. Open the `.slnx` file in Visual Studio. If your version cannot open `.slnx` files, open the `.csproj` file instead.
3. Press **F5**.

### Part 3

1. Open the solution in Visual Studio.
2. Create the database. In **SQL Server Object Explorer**, open **(localdb)\MSSQLLocalDB**, choose **New Query**, and run:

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

3. Optional: run `dbo.userTasks.data.sql` to add sample tasks.
4. Press **F5**.

The app connects with this connection string, set in `TasksRepository.cs`:

```
Data Source=(localdb)\MSSQLLocalDB; Initial Catalog=CyberBot; Integrated Security=True;
```

### Welcome sound

| Part | Where it looks for `HAPPYCODERAWARENESSBOT.wav` |
|---|---|
| Part 1 | A fixed folder on the author's computer (set in `voiceGreeting()`) |
| Part 2 and 3 | An `Audio` folder next to the running program |

In every part, the bot carries on if the sound file is not found.

## Troubleshooting

| Problem | Fix |
|---|---|
| **Part 1:** "Audio not available" | Change the file path in `voiceGreeting()` in `Chatbot.cs` to where the `.wav` file is on your computer. |
| **Part 2 and 3:** no welcome sound | Create an `Audio` folder in the project, add the `.wav` file, and set **Copy to Output Directory** to **Copy if newer**. |
| **Part 1:** "Input must contain only letters" | Type words only. Numbers, such as "2fa", are not accepted in the console version. |
| **Part 1:** "Sorry, I couldn't find information" | Use a topic name, or type `help` to see the list. |
| **Part 3:** "Cannot open database CyberBot" | Create the database and table using the SQL above. |
| **Part 3:** tasks fail with a connection error | Check that LocalDB is installed by running `sqllocaldb info` in a command prompt. |
| Visual Studio can't open the `.slnx` file | Update Visual Studio 2022, or open the `.csproj` file instead. |
| No voice | Press **Voice Toggle** to turn it on, and check that Windows has a speech voice installed. |
| The login rejects a name | Part 1 accepts letters, spaces and hyphens. Parts 2 and 3 accept letters only. |

## Known limitations

- **Windows only**, because of `System.Speech` and WPF.
- **Part 1:** the sound path is fixed to one computer, and the GitHub Actions workflow builds with the .NET 6 tools, which may not suit a .NET Framework project.
- **Part 2 and 3:** asking about "password" can return the general tip instead of a password tip, because the keyword list uses `password` while the tips are stored under `password safety`. The keyword `social enginnering` is also spelled wrongly, which has the same effect.
- **Part 2 and 3:** scams and privacy have quick-topic buttons but no tips of their own yet.
- **Part 3:** reminder dates are stored and shown but do not trigger alerts, the activity log is not saved when the app closes, and the NLP is keyword-based, so very unusual wording may not be understood.

## Author

**Ntokozo Happiness Tshabalala** 
