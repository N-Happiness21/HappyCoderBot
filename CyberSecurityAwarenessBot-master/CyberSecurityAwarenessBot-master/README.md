# CyberSecurityAwarenessBot


# Overview

The Cybersecurity Awareness Bot is an interactive console-based application designed to educate users about cybersecurity threats and best practices. The bot provides information on various security topics, offers tips for staying safe online, and features an engaging user interface with visual elements and sound effects.

# Screenshot of the CI Workflow 
<img width="1910" height="1070" alt="Screenshot 2026-04-13 122614" src="https://github.com/user-attachments/assets/e7ac2833-61ac-460d-9340-1bc548263032" />


# Features
### Core Functionality
- Interactive Q&A: Ask questions about cybersecurity topics and receive informative responses

- Topic Recognition: The bot can identify keywords in user input to provide relevant information

- User Validation: Ensures proper name input with validation rules

- Exit Command: Type 'exit' at any time to end the session

# Cybersecurity Topics Covered
### The bot provides information on the following topics:

- Phishing attacks

- Malware

- Ransomware

- Social engineering

- Password security

- Two-factor authentication (2FA)

- Data breaches

- Cyber hygiene

- Firewalls

- Encryption

### General Interactions
- Greetings (hello, hi, hey)

- Bot status ("how are you")

- Bot identification ("what is your name")

- Capabilities ("what can you do")

- Purpose explanation ("purpose")

- Help and available topics ("help", "what can I ask")

# User Interface Features
- ASCII Art Logo: Visually appealing security-themed logo

- Color-Coded Output: Different colors for different message types

- Green: Welcome messages and bot responses

- Cyan: User prompts and topic lists

- Yellow: Information headers

- White: Topic descriptions

- Red: Exit options and error messages

- Typing Effect: Text appears with a typewriter-style animation

- Audio Greeting: Plays a welcome sound on startup

- Visual Separators: Clear visual boundaries between sections

# System Requirements
### Prerequisites
- Windows operating system (for full audio support)

- .NET Framework or .NET Core compatible runtime

# Dependencies
### The application uses the following .NET namespaces:

- System.Speech.Synthesis - For text-to-speech functionality

- System.Media - For playing audio files

- System.Text.RegularExpressions - For input validation

- System.Threading - For typing effect animation

# Audio File Requirement
### The application expects a welcome audio file at:

- text
C:\Users\Ntokozo & Jabulile\source\repos\CyberSecurityAwarenessBot\VoiceGreeting.wav
Note: If this file path is incorrect or the file is missing, the application will still run but the voice greeting will not play.

# Installation
- Clone or download the repository

- Ensure the audio greeting file is placed in the correct directory (or update the file path in the voiceGreeting() method)

- Open the solution in Visual Studio or your preferred C# IDE

- Build the solution to restore dependencies

- Run the application

# Usage Guide
## Starting the Application
- Launch the executable

#### The ASCII logo and welcome message will display

- A sound greeting will play (if available)

- You will be prompted to enter your name

#### Entering Your Name
- Names must be at least 2 characters long

- Only letters (A-Z), spaces, and hyphens are allowed

- Type 'exit' to quit the application

#### Interacting with the Bot
- After entering your name, the bot will display a list of suggested topics:

- Password safety and best practices

- Identifying phishing emails and scams

- Safe browsing habits

- Protecting yourself from cyber threats

- Exit

## You can:

- Type a topic name directly (e.g., "phishing", "password security")

- Ask general questions (e.g., "hello", "what can you do")

- Type 'exit' to end the session

# Code Structure
## Class: Chatbot
- The main class containing all bot functionality.

## Key Methods
#### Method	Description
- run()	- Main entry point that orchestrates the bot flow
- voiceGreeting()	- Plays the welcome audio file
- ASCIILogo()	- Displays the cybersecurity-themed ASCII art
- greeting()	- cShows initial welcome message and topic list
- getUserName()	Collects and validates user name input
- startConversation()	Main interaction loop for user queries
- TypeText()	Static method for animated text output

## Data Structure
- The cyberSecurityTopics dictionary stores all topic-response pairs, allowing for easy expansion and modification.

# Improvements from Previous Version
## This version includes several enhancements over the legacy codebase:

- Improved User Interface: Better visual formatting with color coding and ASCII art

- Enhanced Validation: More robust name validation with specific error messages

- Typing Effect Animation: More engaging text presentation

- Clearer Topic Suggestions: Structured display of available topics

- Better Error Handling: More descriptive error messages for invalid input

- Cleaner Code Organization: Methods are more focused and readable

- Console Title: Sets window title for better identification

# Troubleshooting
#### Audio Not Playing
- Verify the .wav file exists at the specified path

- Update the file path in the voiceGreeting() method to match your system

- The bot will continue to function without audio

#### Name Validation Errors
- Ensure names contain only letters, spaces, or hyphens

- Names must be at least 2 characters long

- Cannot be empty or whitespace only

#### Bot Not Responding to Topics
- Try using single keywords (e.g., "phishing" instead of "tell me about phishing")

- Type "help" to see the list of supported topics

- Check for spelling errors

# Future Enhancements
## Potential features for future versions:

- Save conversation history

- Add more cybersecurity topics

- Implement quiz functionality to test user knowledge

- Add support for multi-word topic detection

- Create a web-based version

- Add more audio feedback options

# Author
**Ntokozo Happiness Tshabalala**


