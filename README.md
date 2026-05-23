# TextWriter

> A small utility that will type out text by individual characters per second.

TextWriter is a lightweight utility for Unity that creates a typewriter-style text effect using C# and TextMeshPro. It supports rich text formatting and is designed to be quick to drop into existing projects with minimal setup.

---

## Features

- Typewriter-style text animation
- Adjustable characters-per-second speed
- Full TextMeshPro rich text support
  - Color tags
  - Bold/italic formatting
  - Other TMP rich text tags
- Lightweight setup
- Supports:
  - Single text writers
  - Multiple text writers through matching class names
- Simple architecture built around 3 core classes
- Includes sample scene

---

## Preview

### Screenshot
![TextWriter Screenshot](Images/TextWriterScreenshot.png)
![TextWriter Screenshot](Images/InspectorScreenshot.png)

### GIF Demo
![TextWriter Demo](Images/demo.gif)`

---

## Requirements

- Unity 6000.3.6f1
- TextMeshPro

---

## Installation

1. Clone the repository:

```bash
git clone https://github.com/johnschafer/TextWriter
```

2. Copy the scripts into your Unity project.

3. Import TextMeshPro if it is not already installed in your project.

---

## Basic Setup

### Option 1 — Single Text Writer

1. Create an empty GameObject
2. Add the `TextWriter` component
3. Add `SingleTextWriter` directly to your TextMeshPro text object

---

### Option 2 — Multiple Text Writers

1. Create an empty GameObject
2. Add the `TextWriter` component
3. Place multiple text writer components under the parent
4. Use matching class names for automatic pairing/setup

---

## Rich Text Support

TextWriter fully supports TextMeshPro rich text formatting while typing.

Example:

```csharp
"This is <color=red>red</color> text."
```

---

## Included Content

- 3 core utility classes
- Sample scene
- TextMeshPro integration

---

## Intended Use Cases

This utility works well for:

- Dialogue systems
- RPG conversations
- VN-style text
- UI flavor text
- Tutorials
- Story-driven games
- Retro/typewriter effects

---

## License

This project is released under the CC0 License.

You are free to:
- Use
- Modify
- Distribute
- Commercialize

No attribution required.

---

## Repository

https://github.com/johnschafer/TextWriter