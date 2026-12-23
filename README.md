# Reading Tracker

A .NET MAUI app for finding books a personal library and tracking your reading.
Book date comes from [Open Library](https://openlibrary.org).

## Features

### Search
- Search Open Library by ttile (up to 20 results)
- View cover, authors, first publication year and edition count
- Add books to your library, with duplicates prevented
- Reuse saved search results for 7 days

### Library
- Search your books by title or author, with closes matches first
- View all books, or filter by Want to Read, Currently Reading or Completed
- Sort by title, author, date added, date completed or rating
- Update status, current page and total pages
- Status updates automatically when you change the current page
- Marking a book Completed sets it to the last page, if the page count is known
- Rate books from 1 to 5 stars, tapping the same star again clears it
- Write a short review of up to 100 characters

### Statistics
- Progress ring for your annual reading goal
- Average rating and top author for books completed this year
- Monthly chart of books completed this year

### Settings          
| Setting             | Options                                                          | Default option |
|---|---|---|
| App theme           | Light, Dark, System                                              | System         |
| Book cover          | Small, Medium, Large                                             | Medium         |
| Library view        | List, Grid                                                       | List           |
| Sort order          | Title, Author, Recently added, Recently completed, Highest rated | Recently added |
| Annual reading goal | 4, 8, 12, 16, 20, 24, books                                      | 12             | 

### Adaptive layout
- Sidebar navigation on Windows, tab bar on other platforms
- Grid view shows 2 columns on phones and 4 on other devices
- The book details panel fills narrow screens, under 700 units wide screens

## Tech Stack
- .NET 10 MAUI
- C# and XAML
- MVVM with data binding and dependency injection
- Open Library Search and Covers APIs
- `System.Text.Json` for serialization
- `GraphicsView` for progress ring

## Target Platforms
| Platform     | Minimum version |
|---|---|
| Android      | 5.0             |
| Windows      | 10              |
| IOS          | 15.0            |
| Mac Catalyst | 15.0            |

## Getting Started

### Prerequisites
- .NET 10 SDK
- .NET MAUI workload
- Visual Studio with MAUI support, or the .NET CLI
- A Mac with `Xcode` for IOS and Max Catalyst builds
- An internet connection for new searches

### Installation
```bash 
git clone <repository-url>
cd <project-folder>
dotnet workload install maui
dotnet restore
```

### Run 
In Visual Studio, open the project, choose a target device and press F5

From the command line:
```base
# Android (emulator or connected device)
dotnet build -t:Run -f net10.0-android

# Windows
dotnet build -t:Run -f net10.0-windows10.0
```

## Project Structure
| Folder        | Contents                                                                   |
|---|---|
| `Pages/`      | Search, Library, Statistics and Settings Screen                            |
| `ViewModels/` | Presentation logic                                                         |
| `Models/`     | API, library, settings and statistics models                               |
| `Services/`   | Open library access, library storage, settings, caching and layout helpers |
| `Controls/`   | Reusable settings row                                                      |
| `Charts`      | Progress ring drawing                                                      |
| `Resources`   | Styles, templates, images and fonts                                        |

## Data Storage
Your library, reviews and settings are stored on your device. Searches and cover downloads are requested from Open Library.
| Data                  | Location                             |
|---|---|
| Library               | `mylibrary.json` in app data folder  |
| Searches results      | `cached_searches` in app data folder |
| Covers of added books | `book_covers` in app data folder     |
| Settings              | .NET MAUI `Preferences`              |

Newly added books are saved straight away. Later edits are saved when you leave the Library page.

## Offline Use
Your library is available offline, and covers are saved when you add books while online.
Repeating an earliar search can load its saved results.
