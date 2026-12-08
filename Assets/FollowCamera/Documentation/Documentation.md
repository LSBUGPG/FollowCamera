# Follow Camera

This package includes a script called `FollowCamera` which moves a game object around following another `Transform`. It also contains this documentation and an example scene to demonstrate how to use it.

To use this script in a new project: attach `FollowCamera.cs` to a camera in the scene. Drag the transform of the object that you want the camera to follow into the `Player` slot. If you want it to follow in both X and Y, then tick both boxes, or just tick one for following in one direction. The `Look Ahead` slot describes how far in front of the object, the camera should place itself. The `Time` slot is used to set how fast the camera moves towards the target.

![Camera Component](CameraComponent.png)

## How it works

First it finds the target position to go to, based on the location of the `player` transform. Then it uses the `lookAhead` variable to move the target position forward relative to the `player` transform.

> [!NOTE]
> This is for a 2D project, so in this case the forward direction of the `player` transform, is actually the right vector. When the transform is rotated around the Y axis by 180 degrees, then the sprite is flipped and the right vector points to the left.

Then it moves by using the Unity `SmoothDamp` function to smoothly move to the target position. The `time` member variable controls how fast this function moves the object.

> [!NOTE]
> If the `player` transform that you are following is moved by a `Rigidbody2D`, then the `Interpolation` parameter needs to be set to `Interpolation` or `Extrapolation`. Otherwise the camera movement will be juddery.

## How to extend

You might want extend this behaviour to work with a top down 2D game. In that case, you would need handle the `lookAhead` variable as a Vector not as a single value.