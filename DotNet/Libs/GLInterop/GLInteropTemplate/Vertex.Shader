#version 330 core
layout (location = 0) in vec3 position;
layout (location = 2) in vec2 texCoord;

uniform mat4 modelViewMatrix;
uniform mat4 projectionMatrix;

out vec2 TexCoord;

void main()
{
    TexCoord = texCoord;
    gl_Position = projectionMatrix * modelViewMatrix * vec4(position, 1.0);
}
