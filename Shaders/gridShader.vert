#version 330 core

layout(location = 0) in vec3 aPosition;

uniform mat4 view;
uniform mat4 projection;
uniform vec3 cameraWorldPos;

out vec3 WorldPos;

void main(){
    vec4 localPosition = vec4(aPosition, 1.0);
    float quadScale = 500.0;
    localPosition.xz *= quadScale;

    vec3 gridCenter = floor(cameraWorldPos);

    vec4 worldPosition = localPosition;
    worldPosition.x += gridCenter.x;
    worldPosition.z += gridCenter.z;

    worldPosition.y = 0.0;

    gl_Position = projection * view * worldPosition;

    WorldPos = worldPosition.xyz;
}
