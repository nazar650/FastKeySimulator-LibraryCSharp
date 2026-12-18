# FastKeySimulator V 1.2.4
The **FastKeySimulator library** for C# allows programmatic control of the keyboard and mouse in Windows via the WinAPI. It uses the low-level **SendInput API**, which emulates physical key presses, mouse clicks, and cursor movements.
Key Features

---
## Key Features

### 1. Keyboard
- **Keystrokes**
- **Supports multiple keys pressed simultaneously**
- **Layout-independent** (QWERTY, RUS, ENG, etc.)

### 2. Mouse
- **Left, Right, and Middle clicks**
- **Left, Right, and Middle button hold**
- **Scroll wheel support**
- **Set cursor position**
- **Move the cursor to absolute coordinates**
- **Move the cursor by screen percentage**
- **Smooth cursor movement**
- **Get current cursor coordinates**
---
## Keyboard Simulation with FastKeySim
The **FastKeySim** class allows you to easily simulate keyboard and mouse input in your C# applications. You can press single keys or key combinations with a single method call, without worrying about low-level WinAPI details.The **KeyBoardClick()** method allows you to simulate pressing single keys or key combinations on the keyboard with just one call. It handles both the press and release events, so Windows sees it as a real key press.

### How to use **KeyBoardClick(int timeDelay,params ushort[] scanCode)**
- **timeDelay** - Delay in milliseconds before releasing the key.
  - If **timeDelay** < 6 a single key/key combination is pressed.
  - If **timeDelay** >= 6 the keys will be held down for the specified time before being released.
- **scanCode** – one or more scan codes of the keys to press. You can pass both individual keys and combinations.
```csharp
using FastKeySimulator;
internal class Program
{
    private static async Task Main(string[] args)
    {
        FastKeySim fast=new FastKeySim();
        // Press a single key
        await fast.KeyBoardClick(0,ScanCode.W);
        // Press a key combination (0,RShift + w)
        await fast.KeyBoardClick(0,ScanCode.RShift,ScanCode.W");
        // Press multiple keys (0,Alt + RShift)
        await fast.KeyBoardClick(0,ScanCode.Alt,ScanCode.RShift);
    }
}
```
## Mouse Simulation with FastKeySim

- The FastKeySim class also provides powerful tools for simulating mouse input in your C# applications. It allows you to perform mouse clicks, scroll the mouse wheel, move the cursor to specific screen positions, and create smooth cursor movements -
  all with simple and high-level method calls.

- The **MouseClick()** method allows you to simulate left, right, and middle mouse button clicks. It automatically handles both the press and release events, so Windows recognizes the action as a real physical mouse click.In addition, it supports holding down the left, right,
  and middle mouse buttons until they are released.

- The **MouseClickRelease()** method releases mouse buttons previously held down using **MouseClick()**.

- The **MouseScrollWheel()** method allows you to simulate mouse wheel scrolling. You can scroll up or down by specifying the number of steps and control the scrolling speed using a time delay.

- The **MouseSetCursorPos()** method allows you to instantly move the mouse cursor to any position on the screen using absolute coordinates or screen percentages.

- The **CursorMotion()** method allows you to smoothly move the mouse cursor by a specified number of pixels.
- 
- The **GetCursorPos()** method allows you to retrieve the current mouse cursor coordinates on the screen.

### How to use **MouseClick(string name,bool Hold)**
```csharp
using FastKeySimulator;
internal class Program
{
    private static void Main(string[] args)
    {
        FastKeySim fast=new FastKeySim();

        // Left mouse click
        fast.MouseClick(Mouse.Left,false);

        // Right mouse click
        fast.MouseClick(Mouse.Right,false);

        // Middle mouse click
        fast.MouseClick(Mouse.Middle,false);

        // Hold the left mouse button
        fast.MouseClick(Mouse.Left,true);
        // Release the held mouse button
        // Called from another part of the code
        fast.MouseClickRelease();
    }
}
```
### How to use **MouseScrollWheel(int count, int timeDelay)**
- **count** - Number of scroll steps
   - Positive value -> scroll up
   - Negative value -> scroll down
- **timeDelay** - Delay in milliseconds between scroll steps
```csharp
using FastKeySimulator;
internal class Program
{
    private static async Task Main(string[] args)
    {
        FastKeySim fast=new FastKeySim();
        // Scroll up 3 steps
        await fast.MouseScrollWheel(3, 10);

        // Scroll down 2 steps
       await fast.MouseScrollWheel(-2, 15);
    }
}
```
###  How to use  **MouseSetCursorPos(object x, object y)**
Moves the mouse cursor to an absolute position on the screen. Coordinates can be specified in pixels or as percentages of the screen size.
- **x** - X coordinate (pixels) or percentage of screen width
- **y** - Y coordinate (pixels) or percentage of screen height
```csharp
using FastKeySimulator;
internal class Program
{
    private static void Main(string[] args)
    {
        FastKeySim fast=new FastKeySim();
        // Move cursor to position (500, 300)
        fast.MouseSetCursorPos(500, 300);

        // Move cursor to top-left corner
        fast.MouseSetCursorPos(0, 0);

        // Move cursor to the center of the screen (50%, 50%)
        fast.MouseSetCursorPos(0.5f, 0.5f);
    }
}
```
###  How to use **CursorMotion(int x,int y,int steps,int timeDelay)**
- **x**     - Total horizontal movement in pixels
  - Positive value of movement to the right
  - Negative value of movement to the left
- **y**    - Total vertical movement in pixels
   - Positive value of movement to the down
   - Negative value of movement to the up
- **steps** - number of movement steps  
- **timeDelay**  - Delay between steps in milliseconds
```csharp
using FastKeySimulator;
internal class Program
{
    private static async Task Main(string[] args)
    {
        FastKeySim fast=new FastKeySim();

        //Moves 200px right, 100px down, in 20 steps, with 10ms delay.
        await fast.CursorMotion(200, 100, 20, 10);
    }
}
```
###  How to use **MouseGetCursorPos()**
```csharp
using FastKeySimulator;
internal class Program
{
    private static void Main(string[] args)
    {
        FastKeySim fast=new FastKeySim();
        // Get current cursor position
        var cursorPos = fast.MouseGetCursorPos();
        Console.WriteLine($"Cursor Position: ({cursorPos.X}, {cursorPos.Y})");
    }
}
```
