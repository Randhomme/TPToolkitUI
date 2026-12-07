## What is TPToolkitUI ?
It's a windows app, written in C# WPF, to modify files from the game Treasure Planet : Battle at Procyon.  
It can do the following :
- Import/Export mesh files (.mdb) to/from 3d files (.obj and .glb)
- Import/Export mesh scene files (.msb) and modify the properties (nodes, meshes, bones, animations)
- Import/Export world object files (.wot) and modify the properties (which are the definitions basically)
- Import/Export game strings (language txt file and game header files) and string editing

It's named "TPToolkitUI" because it edits multiple type of file, and uses `TPToolkitLib` (a class library) to actually do the work. This app is pretty much a UI to use the class library in an easy way.

When you're done reading, make sure to visit the wiki to make the best use of this app !  
https://github.com/Randhomme/TPToolkitUI/wiki

## How to install
Download the latest release at https://github.com/Randhomme/TPToolkitUI/releases/latest  
(under `Assets` > `TPToolkitUI-v.X.X.X.zip`).  
Extract the zip folder, then open `TPToolkitUI.exe` to start the app.

## How to update
If there is an update, simply download the latest release and replace the exe (it is recommended to not delete `TPToolkitUI.xml` because it contains app settings).  
The app will automatically let you know if there is an update (if you are connected to the internet).

## First time use
When opening the app for the first time, it will ask you to select your TPGame folder. Select the folder where the game is located (the folder with `tp_win32.exe`, `AppSettings.ini` and `String.ini`). Once the folder is selected, the app won't ask you again.  
You can change the folder used at any time by clicking on `App` > `Settings`, then `Browse` to select an other folder, then `Save` to apply the change.

## How to build the app
If you want to build the app yourself, download this repository or clone it using the following command :
```
git clone https://github.com/Randhomme/TPToolkitUI.git
```
Then, open the solution file `TPToolkitUI.slnx` in Visual Studio, and build the app. Note that the version of the app is set in `TPToolkitUI.csproj` (it's v1.0.0 by default).