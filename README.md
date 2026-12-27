# Word Spark

A Wordle-style word game built with C# Windows Forms (.NET Framework 4.8), made as a personal project while working through the C# / OOP courses.

## Gameplay

- Pick a difficulty: Easy (5 letters, 5 minutes), Medium (6 letters, 4 minutes), Hard (7 letters, 3 minutes).
- You get 10 guesses. After each guess the boxes show which letters are right and in place (green), right but in the wrong place (yellow), or not in the word at all (grey).
- The on-screen keyboard greys out letters that are not in the word.
- Win or lose, the result screen shows the word, the guesses used and the time left.

## Project structure

- `frmMainMenu` – main menu
- `frmSetup` – difficulty selection
- `frmHowToPlay` – instructions
- `frmGameScreen` – the game itself (timer, guesses, colouring, keyboard, counters)
- `frmResult` – win / lose screen
- `words.txt` – 60 words, 20 for each word length

## Running it

Open `word spark assets.sln` in Visual Studio 2022 (with the .NET desktop workload) and press F5.

`words.txt` must sit next to the executable: in the project set **Copy to Output Directory = Copy always**, or copy it into `bin\Debug` manually.
