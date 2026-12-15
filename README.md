# Miro Toolkit for BHoM

The Miro Toolkit connects the [Buildings and Habitats object Model (BHoM)](https://bhom.xyz) to [Miro](https://miro.com), a collaborative online whiteboard.

## Purpose

Design and engineering teams plan, coordinate and communicate on shared visual boards. This toolkit lets BHoM workflows write content to a Miro board and read it back, so teams can:

- Create sticky notes, shapes and text on a board from a Grasshopper definition or a script
- Read the items on a board back into BHoM for further processing
- Remove items they pushed, or every item of one type

For example, it can place analysis results on a board automatically, or lay out a diagram drawn in Rhino on a board.

## How it connects

- **One adapter per board.** The `MiroAdapter` takes the board's URL, a `MiroSettings` object with the Miro app's credentials, and an `active` toggle.
- **Tokens stay out of your definitions.** The adapter reads the access and refresh tokens from user environment variables (`MIRO_ACCESS_TOKEN` and `MIRO_REFRESH_TOKEN` by default).
- **Automatic refresh.** Access tokens expire after 60 minutes. When one expires, the adapter refreshes it and saves the new pair back to the same variables. A second Rhino or Excel session picks up the new token without refreshing again.

See the [user guide](WIKI.md) for the one-time setup and an example Grasshopper definition.

## Supported operations

| Operation | How |
|---|---|
| Create a sticky note, shape or text | Push `MiroStickyNote`, `MiroShape` or `MiroText` |
| Read the connected board | Pull `MiroBoard` |
| Read items on the board | Pull `MiroItem`, or a specific type such as `MiroStickyNote` |
| Read or remove specific items | Pull or Remove with a `MiroIdRequest` |
| Remove every item of a type | Remove with the type, e.g. `MiroShape` |

Push only creates new items: pushing the same object twice gives two items. Each pushed or pulled item carries a `MiroId` fragment with its Miro item id and board id.

## What is BHoM?

BHoM (Buildings and Habitats object Model) is an open-source framework for sharing data and methods across disciplines in the built environment. More information is available at [bhom.xyz](https://bhom.xyz).

## Licence

This toolkit is licensed under the GNU Lesser General Public Licence v3.0. See [LICENSE](LICENSE) for details.
