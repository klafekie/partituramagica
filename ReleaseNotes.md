# Partitura Magica Release Notes

## System Requirements

- Windows XP SP2 or higher
- .NET Runtime 3.5
- DirectX 9 (or higher)
- A rather fast graphics adapter. If the music sheets are not scrolling smoothly, it is likely because of your graphics adapter.

## Installation

Just follow the instructions of the provided installer. If you get any error messages, try installing the latest "DirectX End-User Runtime" from https://www.microsoft.com/directx

If this doesn't help, post a support request at https://sourceforge.net/projects/partituramagica/support

## Features

This version already provides the required basic functionality, although the user interface is still very simplistic.

- Allows display of any kind of musical notation (including tablature, handwritten...)
- Configure piece structure with a simple repetition pattern such as AABBA
- Can find the staves on the page automatically
- Easy navigation in the piece while it is being displayed
- Speed can be controlled with a USB footswitch or with the keyboard
- Nice smooth scrolling using DirectX

## Missing Features / Ideas

- Testing on various hardware and newer OS versions; find out exact requirements for the graphics adapter
- Help / End User Documentation
- Directly acquire files from scanner (TWAIN)
- Improve UI look, toolbars, colors
- Allow to choose font (and toolbar) size for the whole application
- Display a marker at the middle of the player view so the user can faster notice that the view is scrolling too fast or too slow
- Zoom support in the main window
- Allow to mark difficult parts and to play them repeatedly (practicing mode)
- Automatically adjust speed according to a metronome. This requires the program to know the number of beats for each individual line. Idea: alternatively use a footswitch to tap in the speed continuously.

## Troubleshooting

This program is still in an early phase. Problems especially with DirectX are likely to occur, because it hasn't been tested on many computers yet.

The first thing to do when observing DirectX related errors is to install the "DirectX End-User Runtime" from https://www.microsoft.com/directx

If this doesn't help, please support this project by leaving a detailed support request at http://sourceforge.net/projects/partituramagica/support

The support request should contain information about your operating system and graphics adapter. The best way to get this is to use the `dxdiag` tool:

1. From the Start menu choose **Run...**
2. Type `dxdiag`
3. Click **Save all Information** and choose a file to store the information
4. Append the file to your support request

> **Note:** It is strongly recommended that you download and install the latest "DirectX End-User Runtime" from https://www.microsoft.com/directx
