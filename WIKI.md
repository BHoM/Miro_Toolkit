# Miro Toolkit: User Guide

## Overview

The Miro Toolkit connects BHoM workflows to a Miro board. You can push sticky notes, shapes and text to the board, pull the board's items back into BHoM, and remove items. Everything runs from a BHoM environment such as Grasshopper.

Each `MiroAdapter` works with **one board**, given by its URL.

---

## One-time setup

### 1. Get the app credentials and your tokens

The toolkit talks to Miro through a Miro app installed on your team. You need four values:

| Value | Belongs to | Lifetime |
|---|---|---|
| Client ID | The app: the same for everyone | Permanent |
| Client secret | The app: the same for everyone | Permanent |
| Access token | You and your team | 60 minutes |
| Refresh token | You and your team | 60 days, replaced on every refresh |

- **Client ID and secret:** get them from the app owner, or from the app's **App Credentials** in the Miro developer settings.
- **Tokens:** authorise the app for your Miro account in the team where it is installed. Miro returns an access token and a refresh token. See Miro's [OAuth 2.0 guide](https://developers.miro.com/docs/getting-started-with-oauth). On a Miro Enterprise plan, authorising the app needs your company's approval first.
- **Scopes:** the app needs `boards:read` and `boards:write`.
- **Board access:** a token only sees boards in the team the app is installed on.

### 2. Store the credentials in user environment variables

Store the four values once, in PowerShell. To keep them out of your shell history and screen, copy each value to the clipboard and run the matching line:

```powershell
[Environment]::SetEnvironmentVariable('MIRO_CLIENT_ID', (Get-Clipboard).Trim(), 'User')
```

```powershell
[Environment]::SetEnvironmentVariable('MIRO_CLIENT_SECRET', (Get-Clipboard).Trim(), 'User')
```

```powershell
[Environment]::SetEnvironmentVariable('MIRO_ACCESS_TOKEN', (Get-Clipboard).Trim(), 'User')
```

```powershell
[Environment]::SetEnvironmentVariable('MIRO_REFRESH_TOKEN', (Get-Clipboard).Trim(), 'User')
```

Keep these values private. Never put a token or the secret in a script file, a panel, a chat or a repository. That includes commands for checking tokens: read the value from the clipboard or a file, as above, rather than typing it into the command.

### 3. Install the toolkit

Build the Miro_Toolkit solution in Visual Studio. The post-build step copies the assemblies to `C:\ProgramData\BHoM\Assemblies`. Close Rhino and Excel first, because the copy fails while they have the assemblies loaded.

---

## Tokens and automatic refresh

- **Reading:** the adapter reads the tokens from the **user** environment variables each time it needs them. A Rhino session started before you set them, or before a refresh, still finds the current values.
- **Refreshing:** when Miro rejects an expired access token, the adapter refreshes it, saves the new access and refresh tokens to the same variables, and sends the request again. A note on the component says: "Miro access token refreshed; new tokens saved to the user environment variables."
- **Several sessions:** if another Rhino or Excel session has already refreshed, the adapter picks up the stored token instead of refreshing again. The note says: "Using the Miro access token refreshed by another session."
- **Expired refresh token:** a refresh token lasts 60 days. If it expires or is revoked, the adapter records an error. Authorise the app again and store the new tokens as in step 2.

To use different variable names, set them on `Create MiroSettings`.

---

## Example Grasshopper setup

```
[C# Script: clientId, clientSecret] ──► [Create MiroSettings] ──┐
                                                                ├──► [MiroAdapter] ──► adapter
[Panel: board URL] ─────────────────────────────────────────────┤
[Boolean Toggle: active] ───────────────────────────────────────┘

[Construct Point] ──► [Create MiroStickyNote (content, position, ...)] ──► [Push] ◄── adapter
                                                                             │
                                                                             ▼ objects (with MiroId)
                                                     [Create MiroIdRequest] ──► [Pull] or [Remove] ◄── adapter

[Type: MiroStickyNote] ──► [Pull] ◄── adapter ──► notes on the board
```

1. **Credentials.** Add a C# Script component with no inputs and two outputs, `clientId` and `clientSecret`, and paste in this `RunScript` method. It works in the Rhino 7 and Rhino 8 C# components.

   ```csharp
   private void RunScript(ref object clientId, ref object clientSecret)
   {
       // Read from the user environment, not the process environment:
       // Rhino only sees the process environment as it was when Rhino started.
       string id = System.Environment.GetEnvironmentVariable("MIRO_CLIENT_ID", System.EnvironmentVariableTarget.User);
       string secret = System.Environment.GetEnvironmentVariable("MIRO_CLIENT_SECRET", System.EnvironmentVariableTarget.User);

       if (string.IsNullOrWhiteSpace(id))
           Component.AddRuntimeMessage(Grasshopper.Kernel.GH_RuntimeMessageLevel.Error, "User environment variable MIRO_CLIENT_ID is not set.");
       if (string.IsNullOrWhiteSpace(secret))
           Component.AddRuntimeMessage(Grasshopper.Kernel.GH_RuntimeMessageLevel.Error, "User environment variable MIRO_CLIENT_SECRET is not set.");

       clientId = id == null ? "" : id.Trim();
       clientSecret = secret == null ? "" : secret.Trim();
   }
   ```

   Connect the outputs straight into `Create MiroSettings`. Don't connect them to a panel, which would show the secret and could save it in the .gh file. The tokens don't pass through the definition at all: the adapter reads them itself.

2. **Adapter.** Connect the settings, the board URL (for example `https://miro.com/app/board/uXjVEDUVwWU=/`, or just the board id) and a Boolean Toggle to `MiroAdapter`. Set the toggle to true to connect. While it is false the adapter does nothing, so you can edit the definition without calling Miro.

3. **Check the connection.** Pull `MiroBoard` to get the board's name, description, team and link.

4. **Push items.** Create items with `Create MiroStickyNote`, `MiroShape` or `MiroText` and push them. Each pushed object comes back with a `MiroId` fragment.

5. **Pull or remove them.** Pass the pushed objects to `Create MiroIdRequest`, then use the request with Pull or Remove. Or pull or remove by type, as described below.

---

## Items

All items have these properties:

| Property | Description |
|---|---|
| `Position` | Centre of the item, as a BHoM `Point`. Z is ignored. See Coordinates below. |
| `Width` | Width in Miro board units |
| `Height` | Height in Miro board units. 0 lets Miro size the item from its content. |
| `Rotation` | Rotation about the centre, in radians, anticlockwise positive as seen in Rhino's Top view |
| `ParentId` | Id of the frame the item sits in; empty for items on the canvas |

### Sticky notes

Use `Create MiroStickyNote`.

| Input | Description |
|---|---|
| `content` | Text of the note |
| `position` | Centre point; null means the canvas centre |
| `width` | Width. Miro sets the height from the width. |
| `colour` | Background colour, from a named list (see Colour options) |
| `shape` | `Square` or `Rectangle` |
| `style` | Optional `MiroStickyNoteStyle` for alignment |

Miro does not rotate sticky notes.

### Shapes

Use `Create MiroShape`.

| Input | Description |
|---|---|
| `shapeType` | Outline of the shape (see Shape types) |
| `content` | Optional label inside the shape |
| `position` | Centre point |
| `width`, `height` | Size |
| `rotation` | Radians, anticlockwise positive |
| `style` | Optional `MiroShapeStyle` for fill, border and text |

### Text

Use `Create MiroText`.

| Input | Description |
|---|---|
| `content` | Text to show |
| `position` | Centre point |
| `width` | Width of the text box. Miro sets the height from the content. |
| `rotation` | Radians, anticlockwise positive |
| `style` | Optional `MiroTextStyle` for colour, font size, alignment and a hex background colour |

### Bounding box

`Query BoundingBox` gives the box around an item, rotation included, for drawing in Rhino. An item whose height is still 0 gives a flat box. Pull it after pushing to get the height Miro gave it.

---

## Pulling

| To read | Connect to Pull |
|---|---|
| The connected board | Type `MiroBoard` |
| Every sticky note, shape and text on the board | Type `MiroItem` |
| One kind of item | Type `MiroStickyNote`, `MiroShape` or `MiroText` |
| Specific items | A `MiroIdRequest` |

- **Paging:** the adapter reads the board in pages of 50, up to 10,000 items.
- **Other item types:** images, frames, cards and other types are skipped, with one note listing them.
- **Content as plain text:** Miro stores content as HTML. Pull returns plain text: paragraphs and line breaks become new lines, and other formatting is dropped.
- **Removed items:** an id that is no longer on the board gives the warning "Miro item … was not found on the board. It may have been removed."

---

## Removing

| To remove | Connect to Remove |
|---|---|
| Specific items | A `MiroIdRequest` |
| Every item of one type on the board | The type, e.g. `MiroShape`. **This includes items other people created.** |

### MiroIdRequest

`Create MiroIdRequest` builds the request in one of two ways:

- **From objects:** pass objects that were pushed or pulled. It reads their `MiroId` fragments and warns about objects that have none.
- **From ids:** pass a list of Miro item ids. The Miro UI doesn't show item ids, so this way suits ids you saved from an earlier push or pull.

An empty request does nothing and gives a warning.

Boards can't be created or removed from the toolkit. Manage them in Miro.

---

## Coordinates

Positions follow Rhino's convention, so a board drawn in Rhino's Top view looks the same in Miro:

- (0, 0) is the centre of the board canvas.
- X increases to the right, and Y increases **upwards**.
- Miro's own Y axis points down the screen. The adapter flips Y in both directions, which also reverses the direction of rotation.
- 1 Miro board unit is 1 model unit.
- Rotation is in radians, anticlockwise positive. The adapter converts it to and from Miro's clockwise degrees with the Localisation_Toolkit.

---

## Colour options

Sticky note colours come from a fixed list:

`LightYellow`, `Yellow`, `Orange`, `LightGreen`, `Green`, `DarkGreen`, `Cyan`, `LightPink`, `Pink`, `Violet`, `Red`, `LightBlue`, `Blue`, `DarkBlue`, `Gray`, `Black`

Shape fill, border and text colours are hex codes, for example `#ffffff` for white or `#1a1a1a` for near-black. A text background must be a hex code; `transparent` (the default) means no background.

---

## Shape types

`Rectangle`, `RoundRectangle`, `Circle`, `Triangle`, `Rhombus`, `Parallelogram`, `Trapezoid`, `Pentagon`, `Hexagon`, `Octagon`, `Star`, `Cross`, `Arrow`, `Callout`

---

## Troubleshooting

| Message | Cause and fix |
|---|---|
| "Adapter is not connected…" | Set `active` to true and read the adapter component's errors. |
| Missing environment variable, with setup commands | A token variable isn't set. Store it as in the one-time setup. |
| 404 Not Found | The board URL is wrong, or the board isn't in the team the app is installed on. |
| 403 Forbidden | The app is missing the `boards:read`/`boards:write` scopes, or the board is in another team. |
| 400 Bad Request | Miro rejected a field; the message includes Miro's response, which names it. |
| 429 Too Many Requests | Miro's rate limit. Wait a minute and try again. |
| Refreshing failed | The refresh token has expired (after 60 days) or was already used. Authorise the app again and store the new tokens. |

---

## Limitations

- Push only creates. Pushing the same object twice creates two items, and there is no update yet.
- If any object in a Push fails, BHoM's Push returns no objects, even those Miro created. Look on the board for items that were created.
- Only sticky notes, shapes and text are converted. Other item types are skipped on Pull.
- Formatting in content (bold, links) is lost on Pull.
- Items inside frames have a `ParentId`, but frames themselves are not supported yet.
