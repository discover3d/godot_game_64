# Godot 4 Character Creator

![image](https://github.com/gudatr/Godot4CharacterCreator/blob/main/Avatar.png?raw=true)

### Introduction

A 3d character creator for Godot 4.2+ based on lexpartizan/Go_MakeHuman_dot

The system is currently capable of all the things the original Godot 3.X system is but nothing really more.
I have added a roadmap regarding upcoming features.

### Why C# when the original Repo is entirely GDScript? 

Originally I switched over from Unity to Godot due to the massive PR and financial desaster Unity caused in September 2023. I grew to love godot, porting my existing code to it, but I never quite got the hang of GDScript. While it does now support type hinting and they are working on performance improvements I think that continuing using what I am used to will be a lot more productive.

If you want to fork the whole thing from the original author and do a GDScript variant for Godot 4, check out the following video by Nitrox Nova.
You should end up with a working variant and get an introduction to the project's generative workflow:

https://www.youtube.com/watch?v=qbJugnibj04

### Roadmap

#### 1. Expression Player (current)

The project is already capable of applying emotions, apparel and morphing the default body. The one thing that is missing to me here is the ability to bring the characters to life. For this I propose a script that exposes an API that:

- Morphs the characters mood expression dynamically
- Makes them blink in realistic intervals
- Lip syncs based on AudioBus throughput
- Adds random variations to eye and head movement
- Adds the ability for the characters to head track a position or node

#### 2. Fixing animations

The animation setup is for some reason not working properly. Added animations end up being very janky or sometimes straight up wrong. Figuring this out is essential for the project to be used by anyone really. I suspect this will take a lot of time and will be extremely tedious but it could be just a single checkbox somewhere I am not seeing.

#### 3. C# API

Once all the components are in place it is time to create a proper API for character creation so everyone has the ability to create their own character UI around it. This will also include preset creation and loading.

#### 4. Better Default UI

For those more interested in rapidly developing their game and not do what I am doing here :D, I want to add a more adjustable default UI that also auto-scales properly.

#### 5. Performance optimizations

With the generative workflow of removing the blendshapes from the base model lexpartizan has already achieved quite a feat. This drastically reduces VRAM usage and improves runtime performance as a lot less vertex manipulations have to happen. 
I am sure there are also still a lot of areas that can be improved, especially once the code required for the other steps has been added.

#### Contributions

Right now I have no idea how we would go on best about this, as a concrete direction for the project has yet to be established.
I would be glad if someone could figure out what is wrong with the animation setup, though.

If you contribute to the project, please specify what license applies to your assets at the time of committing, otherwise you agree for them to be published under CC0.
No licenses more restrictive than CC-BY 4.0 will be accepted.

CC-BY 4.0 https://creativecommons.org/licenses/by/4.0/
CC-BY 1.0 https://creativecommons.org/licenses/by/1.0/

#### Licensing

Since a lot of the content used within the project originates from MakeHuman or its community, the MakeHuman license text was added as a reference.
This project does not use any code from the MakeHuman codebase which falls under the GNU Affero General Public License.
It only uses assets licensed under CC0 1.0 by the original MakeHuman Team / Contributors or specifies which licenses apply for the asset individually.

##### All these licenses allow at least closed source usage with credits visible in your product.


