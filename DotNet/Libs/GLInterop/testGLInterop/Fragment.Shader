#version 330

in vec2 texCoord;
in vec3 Normal;
out vec4 outputColor;

uniform sampler2D gSampler;
uniform vec3 lightDir;

void main()
{
	float f = abs(dot(Normal, lightDir));
	vec4 t = texture(gSampler, texCoord);
	outputColor = t * f;
	//outputColor.b = 1.0f;
	outputColor.a = t.a;
}
