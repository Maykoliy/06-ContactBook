# 06 — Contact Book

Store contacts (name + phone), list them, and search by name. This is your first
real step into **object-oriented programming (OOP)**.

## What you learn here (new)
- **Classes** — define your own type (`Contact`) that groups related data
- **Properties** — `Name` and `Phone` belonging to each object
- **Constructors** — set an object's starting values when it's created with `new`
- **`List<Contact>`** — a list of your OWN objects (not just strings)
- **String comparison** — case-insensitive search with `StringComparison.OrdinalIgnoreCase`

## How it works
The `Contact` class describes one contact. `Main` keeps a `List<Contact>` and the menu
adds new `Contact` objects, lists them, or searches them by name.

## Run it
```bash
dotnet run
```
