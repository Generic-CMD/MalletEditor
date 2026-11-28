[![demo](https://img.shields.io/discord/1472072882724143271?logo=discord)](https://discord.gg/rvcGcRMQdV)

![Mallet Editor](https://github.com/Generic-CMD/MalletEditor/blob/main/icons/malletlogos/boot_splash.png)

# Mallet Editor

Mallet is a 3D map editor for Stormworks: Build and Rescue. It includes the ability to add, place, and modify all types of objects in tiles.

![editor](https://github.com/Generic-CMD/MalletEditor/blob/main/images/screenshot.png)

# Installation

Download the zip file for your architecture and operating system from the [releases page](https://github.com/Generic-CMD/MalletEditor/releases) . Extract the editor to a location and run `malleteditorwin64.exe`. The editor will attempt to detect your game's appdata directory and steamapps directory, but it is your responsibility to ensure those paths are correct **before** using the editor. 

# Controls

All relevant editor controls can be found in the editor scene by navigating to ``Help > Keybinds.`` If you'd like to hide any UI elements, navigate to ``Help > View.`` To edit tile properties, such as ``purchase_cost,`` navigate to ``Edit > Select Tiles``. 

![keybinds](https://github.com/Generic-CMD/MalletEditor/blob/main/images/keybinds.png)

# Starting your First Project

Start by selecting ``Create New Project``, or if you wish to continue working on an existing mod, ``Create Project from Stormworks Mod``. Name your project and proceed. You will be presented with a selector menu that will allow you to pick which tiles you want to edit from a given continent. Use the tabs on the top left to move between continents. You can hold ``LMB`` and drag to speed up this process. When ready, click ``Continue to Editor`` on the top right.

Please note: Mallet currently does **not** support moon tiles or editing tiles from two continents at once.

You have now reached the editor scene. On the top left, you can find dropdown menus that are relevant for saving and other editor functions. On the left, you will find the ``toolbar`` that includes movement gizmos and brushes.

On the bottom of the editor window, you will find the ``Project Explorer``, where you can navigate all files from either your project folder or Stormworks directory. You can double click on ``.mesh`` or ``.phys`` nodes to add that file to the project. You can also hold shift to select multiple and click ``Add Selected to Project``. 

On the right of the screen, you will find the ``Asset Manager`` and ``Property Menu``.  You can use the asset manager to add ``Assets`` you've made to the project. the ``Property Menu`` will allow you to modify properties of an object including Transforms, ID, ParentID, and object-relevant fields.

To select an object, simply click on it. To select multiple, you can hold ``shift`` and click. 

When you are ready to save your work, you can either hit ``CTRL+S`` or ``File > Save``. 

# Assets

Mallet includes the ability to create groups of objects called ``Assets``. Assets are practically tiles themselves, except they are place-able and serialize as normal objects. Assets will reconstruct whenever the project is reloaded, allowing them to persist between saves and sessions. Furthermore, updating the composition of an asset in the ``Asset Editor`` will update the composition of all instances of that asset in the project. 

On the top left, if you click on the ``Main Scene`` dropdown, you can change to the ``Asset Editor`` which will allow you to create and modify assets. To create an asset, hit the ``Create an Asset`` button (folder icon) on the right side of the Asset Manager. Name the asset and hit OK. Now, you can add and modify meshes or other objects just like any tile in the main editor. When you've finished your asset, hit ``Save`` on your asset's Asset Manager listing, and return to the Main Editor.

You can add your asset to the scene by clicking ``add`` on the asset's listing in the manager. The asset can now be transformed like other objects in the editor scene. 

# Preferences

You can change editor preferences in ``File > Editor Preferences``. However, you will not be able to modify ``Directory`` in a project, as you can only change it from the main menu. You will be able to modify Tree Quality, Editor Brightness, and change the duration of autosaves here. 

# Tools

Mallet includes tools like the ``Tree Brush`` and the ``Mineral Brush``. Also, the editor allows you to import train lines derived from a .OBJ file. Future plans include the addition of an ``Array`` tool.

# Issues

If you want to report any issues, need assistance, or want suggest features, use the [discord](https://discord.com/invite/rvcGcRMQdV). 

# License 

GNU General Public License
