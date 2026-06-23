#version 330

uniform mat4 projectionMatrix;
uniform mat4 modelViewMatrix;

layout (location = 0) in vec4 inPosition;
layout (location = 1) in vec2 inTextel;
layout (location = 2) in vec3 inNormal;

out vec2 texCoord;
out vec3 Normal;

void main()
{
	gl_Position = projectionMatrix*modelViewMatrix*inPosition;
	//gl_Position = modelViewMatrix*projectionMatrix * inPosition;
	texCoord = inTextel;
	Normal = vec3(normalize(modelViewMatrix*vec4(inNormal, 0)));
	//Normal = vec3(normalize(vec4(inNormal, 0)));
}
